using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Objects;
using StardewValley.Buffs;

namespace UsefulHats
{
    public class ModEntry : Mod
    {
        private ModConfig Config = null!;
        private const SButton LogHatKey = SButton.F5;

        private const string HatBuffId = "byLinnea.UsefulHats_HatBuff";

        private string? lastAppliedHatId;

        private readonly HashSet<string> costumeHandledToday = new();
        private bool tooltipShowsCostume;
        private bool costumeSeeded;
        private NPC? pendingCostumeGreeting;
        private static bool IsHalloween =>
            Game1.season == Season.Fall && Game1.dayOfMonth == 27;

        private bool ShowCostumeTooltip =>
            IsHalloween && this.Config.EnableHalloweenCostumes;

        public override void Entry(IModHelper helper)
        {
            this.Config = this.Helper.ReadConfig<ModConfig>();

            this.Monitor.Log("Useful Hats loaded!", LogLevel.Debug);

            helper.Events.Input.ButtonPressed += this.OnButtonPressed;

            helper.Events.GameLoop.UpdateTicked += this.OnUpdateTicked;

            helper.Events.Content.AssetRequested += this.OnAssetRequested;

            helper.Events.GameLoop.DayStarted += this.OnDayStarted;
        }

        private void OnUpdateTicked(object? sender, UpdateTickedEventArgs e)
        {
            if (!Context.IsWorldReady)
                return;

            if (!e.IsMultipleOf(15))
                return;

            Hat? wornHat = Game1.player.hat.Value;
            string? wornHatId = wornHat?.ItemId;

            HatStats? stats = null;
            if (wornHatId != null)
                this.Config.Hats.TryGetValue(wornHatId, out stats);

            bool hasBuff = Game1.player.hasBuff(HatBuffId);

            if (stats is null)
            {
                if (hasBuff)
                {
                    this.Monitor.Log($"Removed {this.lastAppliedHatId}.", LogLevel.Debug);
                    Game1.player.buffs.Remove(HatBuffId);
                    this.lastAppliedHatId = null;
                }
            }
            else if (!hasBuff || this.lastAppliedHatId != wornHatId)
            {
                Buff buff = new Buff(
                    id: HatBuffId,
                    displayName: wornHat!.DisplayName,
                    duration: Buff.ENDLESS,
                    effects: new BuffEffects
                    {
                        FarmingLevel = {stats.Farming},
                        FishingLevel = {stats.Fishing},
                        MiningLevel = {stats.Mining},
                        ForagingLevel = {stats.Foraging},
                        LuckLevel = {stats.Luck},
                        Attack = {stats.Attack},
                        Defense = {stats.Defense},
                        Speed = {stats.Speed},
                        MaxStamina = {stats.MaxStamina},
                        MagneticRadius = {stats.MagneticRadius},
                        Immunity = {stats.Immunity}
                    });
                Game1.player.applyBuff(buff);
                this.Monitor.Log($"Applied {wornHat.DisplayName} buff",LogLevel.Debug);
                this.lastAppliedHatId = wornHatId;
            }
            if (wornHat is not null)
                this.CheckCostumeFriendship(wornHat);

            this.TryShowCostumeGreeting();
        }
        private void OnAssetRequested(object? sender, AssetRequestedEventArgs e)
        {
            if (!e.NameWithoutLocale.IsEquivalentTo("Data/hats"))
                return;

            e.Edit(asset =>
            {
                var data = asset.AsDictionary<string, string>().Data;

                foreach (var pair in this.Config.Hats)
                {
                    string hatId = pair.Key;
                    HatStats stats = pair.Value;

                    if (!data.TryGetValue(hatId, out string? entry))
                        continue;

                    string[] fields = entry.Split('/');

                    List<string> parts = new();

                    foreach ((string name, int value) in stats.GetStats())
                    {
                        if (value != 0)
                            parts.Add((value > 0 ? "+" : "") + $"{value} {name}");
                    }
                    if (Context.IsWorldReady && this.ShowCostumeTooltip && this.Config.CostumeHats.Contains(hatId))
                    {
                        parts.Add(this.Helper.Translation.Get("costume.tooltip"));
                    }

                    if (parts.Count == 0)
                        continue;

                    fields[1] += "\n" + string.Join("\n", parts);
                    data[hatId] = string.Join("/", fields);
                }
            });
        }
        private void CheckCostumeFriendship(Hat wornHat)
        {
            if (!this.Config.EnableHalloweenCostumes)
                return;

            if (!IsHalloween)
                return;

            if (!this.Config.CostumeHats.Contains(wornHat.ItemId))
                return;

            List<string> toAward = new();

            if (!this.costumeSeeded)
            {
                foreach (var pair in Game1.player.friendshipData.Pairs)
                {
                    if (pair.Value.TalkedToToday)
                        this.costumeHandledToday.Add(pair.Key);
                }
                this.costumeSeeded = true;
            }

            foreach (var pair in Game1.player.friendshipData.Pairs)
            {
                string name = pair.Key;
                Friendship friendship = pair.Value;

                if (!friendship.TalkedToToday)
                    continue;
                if (this.costumeHandledToday.Contains(name))
                    continue;

                toAward.Add(name);
            }

            foreach (string name in toAward)
            {
                NPC? npc = Game1.getCharacterFromName(name);
                if (npc is null)
                    continue;

                int points = this.GetCostumePoints(name);
                Game1.player.changeFriendship(points, npc);
                this.costumeHandledToday.Add(name);
                this.Monitor.Log($"{wornHat.DisplayName}: +{points} friendship with {name}", LogLevel.Debug);

                if (this.Config.EnableCostumeDialogue
                    && this.pendingCostumeGreeting is null
                    && !Game1.eventUp
                    && !Game1.isFestival())
                {
                    this.pendingCostumeGreeting = npc;
                }
            }
        }

        private void TryShowCostumeGreeting()
        {
            NPC? npc = this.pendingCostumeGreeting;
            if (npc is null)
                return;

            if (Game1.activeClickableMenu is not null || Game1.eventUp || Game1.isFestival())
                return;

            this.pendingCostumeGreeting = null;

            if (npc.currentLocation != Game1.currentLocation)
                return;

            Translation line = this.Helper.Translation.Get($"costume.dialogue.{npc.Name}");
            string text = line.HasValue() ? line.ToString() : "";

            // an empty entry means "not written yet" — fall back rather than showing a blank box
            if (string.IsNullOrWhiteSpace(text))
                text = this.Helper.Translation.Get("costume.dialogue.default").ToString();

            Game1.DrawDialogue(new Dialogue(npc, $"Mods/byLinnea.UsefulHats/Costume/{npc.Name}", text));
        }
        private int GetCostumePoints(string npcName)
        {
            if (this.Config.CostumeKids.Contains(npcName))
                return this.Config.CostumeKidFriendshipPoints;
            else
                return this.Config.CostumeFriendshipPoints;
        }
        private void OnDayStarted(object? sender, DayStartedEventArgs e)
        {
            if (this.ShowCostumeTooltip != this.tooltipShowsCostume)
            {
                this.tooltipShowsCostume = this.ShowCostumeTooltip;
                this.Helper.GameContent.InvalidateCache("Data/hats");
            }
            this.costumeHandledToday.Clear();
            this.costumeSeeded = false;
            this.pendingCostumeGreeting = null;
        }
        private void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
        {
            if (e.Button != LogHatKey)
                return;

            if (!Context.IsWorldReady)
                return;

            Hat? hat = Game1.player.hat.Value;
            if (hat is null)
            {
                this.Monitor.Log("No hat is currently worn.", LogLevel.Info);
                return;
            }

            this.Monitor.Log(
                $"Worn hat: {hat.DisplayName} " +
                $"| ItemId={hat.ItemId} " +
                $"| QualifiedItemId={hat.QualifiedItemId}",
                LogLevel.Info);
        }
    }
}
