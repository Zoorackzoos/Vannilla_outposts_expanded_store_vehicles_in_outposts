using System.Collections.Generic;
using System.Linq;
using Outposts;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Vehicles;
using VehicleStorageMod;
using Verse;
using Verse.Sound;

namespace VehicleStorageBetterUI
{
    /// <summary>
    /// Trade-screen style dialog for moving vehicles between a caravan and an outpost's
    /// CompVehicleStorage.
    ///
    /// Mode.Store    : caravan -> outpost storage
    /// Mode.Retrieve : outpost storage -> caravan
    /// </summary>
    public class Dialog_ManageVehicles : Window
    {
        public enum Mode { Store, Retrieve }

        // ── layout ──────────────────────────────────────────────────────────
        private const float RowHeight    = 56f;
        private const float ButtonW      = 150f;
        private const float ButtonH      = 40f;
        private const float IconSize     = 48f;
        private const float CheckboxSize = 24f;
        private const float ScrollBarW   = 16f;
        private const float HeaderH      = 35f;
        private const float SubtitleH    = 22f;
        private const float ButtonGap    = 8f;

        // ── state ────────────────────────────────────────────────────────────
        private readonly Outpost            outpost;
        private readonly Caravan            caravan;
        private readonly CompVehicleStorage storage;
        private readonly Mode               mode;

        private List<VehicleRow> rows;
        private Vector2          scrollPos;

        // ── constructor ──────────────────────────────────────────────────────
        public Dialog_ManageVehicles(Outpost outpost, Caravan caravan,
                                     CompVehicleStorage storage, Mode mode)
        {
            this.outpost = outpost;
            this.caravan = caravan;
            this.storage = storage;
            this.mode    = mode;

            doCloseX              = true;
            doCloseButton         = false;
            closeOnClickedOutside = false;
            absorbInputAroundWindow = true;
            forcePause            = true;
        }

        public override Vector2 InitialSize =>
            new Vector2(580f, Mathf.Min(650f, UI.screenHeight - 100f));

        // ── build row list ───────────────────────────────────────────────────
        private void BuildRows()
        {
            rows = new List<VehicleRow>();

            if (mode == Mode.Store)
            {
                foreach (var p in caravan.PawnsListForReading)
                {
                    if (p is VehiclePawn vehicle)
                        rows.Add(new VehicleRow(vehicle));
                }
            }
            else // Retrieve
            {
                foreach (var vehicle in storage.Vehicles)
                    rows.Add(new VehicleRow(vehicle));
            }
        }

        public override void PostOpen()
        {
            base.PostOpen();
            BuildRows();
        }

        // ── main draw ────────────────────────────────────────────────────────
        public override void DoWindowContents(Rect inRect)
        {
            float y = 0f;

            // Title
            Text.Font = GameFont.Medium;
            string title = mode == Mode.Store ? "Store vehicles" : "Retrieve vehicles";
            Widgets.Label(new Rect(0f, y, inRect.width, HeaderH), title);
            y += HeaderH;
            Text.Font = GameFont.Small;

            // Subtitle
            GUI.color = Color.gray;
            string subtitle = mode == Mode.Store
                ? caravan.Name + "  →  " +
                  (outpost.HasName ? outpost.Label : outpost.def.LabelCap.ToString())
                : (outpost.HasName ? outpost.Label : outpost.def.LabelCap.ToString()) +
                  "  →  " + caravan.Name;
            Widgets.Label(new Rect(0f, y, inRect.width, SubtitleH), subtitle);
            GUI.color = Color.white;
            y += SubtitleH + 4f;

            // Scroll list
            float bottomAreaH = ButtonH * 2f + ButtonGap + 16f;
            float listH       = rows.Count * RowHeight;
            Rect  outerRect   = new Rect(0f, y, inRect.width, inRect.height - y - bottomAreaH);
            Rect  viewRect    = new Rect(0f, 0f, outerRect.width - ScrollBarW, listH);

            Widgets.BeginScrollView(outerRect, ref scrollPos, viewRect);
            for (int i = 0; i < rows.Count; i++)
                DrawRow(new Rect(0f, i * RowHeight, viewRect.width, RowHeight), rows[i], i);
            Widgets.EndScrollView();

            // Separator
            Widgets.DrawLineHorizontal(0f, inRect.height - bottomAreaH - 2f, inRect.width);

            // Buttons
            DrawBottomButtons(inRect, inRect.height - ButtonH - 4f);
        }

        // ── draw one vehicle row ─────────────────────────────────────────────
        private void DrawRow(Rect rect, VehicleRow row, int index)
        {
            if (index % 2 == 0) Widgets.DrawAltRect(rect);
            if (Mouse.IsOver(rect)) Widgets.DrawHighlight(rect);

            float x = rect.x + 6f;

            // Checkbox (draw only)
            Rect cbRect = new Rect(x, rect.y + (RowHeight - CheckboxSize) / 2f,
                                   CheckboxSize, CheckboxSize);
            Widgets.CheckboxDraw(cbRect.x, cbRect.y, row.selected, false, CheckboxSize);
            x += CheckboxSize + 8f;

            // Vehicle icon
            Rect iconRect = new Rect(x, rect.y + (RowHeight - IconSize) / 2f, IconSize, IconSize);
            Texture2D icon = row.vehicle.VehicleDef?.uiIcon ?? BaseContent.BadTex;
            GUI.DrawTexture(iconRect, icon, ScaleMode.ScaleToFit);
            x += IconSize + 8f;

            // Name + stats
            Text.Font = GameFont.Small;
            Widgets.Label(new Rect(x, rect.y + 8f, rect.width - x - 4f, 22f),
                row.vehicle.LabelCap);

            Text.Font = GameFont.Tiny;
            GUI.color = Color.gray;
            Widgets.Label(new Rect(x, rect.y + 30f, rect.width - x - 4f, 18f),
                VehicleSummary(row.vehicle));
            GUI.color = Color.white;
            Text.Font = GameFont.Small;

            // Click whole row to toggle
            if (Widgets.ButtonInvisible(rect))
            {
                row.selected = !row.selected;
                if (row.selected)
                    SoundDefOf.Tick_High.PlayOneShotOnCamera();
                else
                    SoundDefOf.Tick_Low.PlayOneShotOnCamera();
            }
        }

        // ── bottom buttons ────────────────────────────────────────────────────
        private void DrawBottomButtons(Rect inRect, float y)
        {
            float halfW   = inRect.width / 2f;
            float padding = 4f;

            // Cancel on the left half, centered within it
            Rect cancelRect = new Rect(padding, y, halfW - padding * 2f, ButtonH);

            // Confirm on the right half, centered within it
            string confirmLabel = mode == Mode.Store ? "Store" : "Retrieve";
            Rect confirmRect = new Rect(halfW + padding, y, halfW - padding * 2f, ButtonH);

            // Select All / Deselect All sit above the main buttons
            float selY       = y - ButtonH - ButtonGap;
            float selBtnW    = (inRect.width - ButtonGap * 3f) / 2f;
            Rect selAllRect  = new Rect(ButtonGap, selY, selBtnW, ButtonH);
            Rect deselAllRect = new Rect(ButtonGap * 2f + selBtnW, selY, selBtnW, ButtonH);

            if (Widgets.ButtonText(cancelRect, "CancelButton".Translate()))
                Close();

            if (Widgets.ButtonText(selAllRect, "Select all"))
            {
                foreach (var r in rows) r.selected = true;
                SoundDefOf.Tick_Low.PlayOneShotOnCamera();
            }

            if (Widgets.ButtonText(deselAllRect, "Deselect all"))
            {
                foreach (var r in rows) r.selected = false;
                SoundDefOf.Tick_Low.PlayOneShotOnCamera();
            }

            bool anySelected = rows.Any(r => r.selected);
            if (!anySelected) GUI.color = Color.gray;
            if (Widgets.ButtonText(confirmRect, confirmLabel) && anySelected)
                Confirm();
            GUI.color = Color.white;
        }

        // ── execute transfer ──────────────────────────────────────────────────
        private void Confirm()
        {
            var selected = rows.Where(r => r.selected).Select(r => r.vehicle).ToList();
            if (!selected.Any()) return;

            if (mode == Mode.Store)
            {
                // Get the VehicleCaravan reference if available
                var vehicleCaravan = caravan as Vehicles.World.VehicleCaravan;
                foreach (var vehicle in selected)
                {
                    if (vehicleCaravan != null)
                        storage.StoreVehicleFromCaravan(vehicleCaravan, vehicle);
                    else
                    {
                        // Fallback: manually move the vehicle
                        caravan.RemovePawn(vehicle);
                        storage.storage.TryAdd(vehicle);
                    }
                }
            }
            else // Retrieve
            {
                foreach (var vehicle in selected)
                    storage.RetrieveVehicleToCaravan(caravan, vehicle);
            }

            Close();
        }

        // ── helpers ───────────────────────────────────────────────────────────
        private static string VehicleSummary(VehiclePawn vehicle)
        {
            var parts = new List<string>();
            parts.Add(vehicle.VehicleDef?.LabelCap.ToString() ?? "Unknown type");

            // Health summary
            if (vehicle.statHandler != null)
            {
                float healthPct = vehicle.statHandler.ComponentsPrioritized
                    .Where(c => c != null)
                    .Select(c => c.HealthPercent)
                    .DefaultIfEmpty(1f)
                    .Average();
                parts.Add("Health: " + healthPct.ToStringPercent());
            }

            // Passengers
            int passengers = vehicle.AllPawnsAboard?.Count ?? 0;
            if (passengers > 0)
                parts.Add(passengers + " aboard");

            return string.Join("  ·  ", parts);
        }

        // ── inner data class ──────────────────────────────────────────────────
        private class VehicleRow
        {
            public readonly VehiclePawn vehicle;
            public          bool        selected;

            public VehicleRow(VehiclePawn vehicle)
            {
                this.vehicle  = vehicle;
                this.selected = false;
            }
        }
    }
}
