using System;
using System.Linq;
using cAlgo.API;
using cAlgo.API.Internals;
using cAlgo.API.Indicators;

namespace cAlgo.Robots
{
    [Robot(TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]
    public class EdgeFinderBreakout : Robot
    {
        [Parameter("Volume (Lots)", DefaultValue = 1.0)]
        public double VolumeInLots { get; set; }

        [Parameter("Label", DefaultValue = "EdgeFinderBreakout")]
        public string Label { get; set; }

        protected override void OnStart()
        {
            Positions.Opened += OnPositionOpened;
        }

        protected override void OnBar()
        {
            // Cancel all pending orders created by this bot
            foreach (var order in PendingOrders)
            {
                if (order.Label == Label)
                {
                    CancelPendingOrder(order);
                }
            }

            // Calculate High and Low of the previous bar
            // Index 1 is the last closed bar
            double high = Bars.HighPrices.Last(1);
            double low = Bars.LowPrices.Last(1);

            // Calculate volume
            double volume = Symbol.QuantityToVolumeInUnits(VolumeInLots);

            // Check for existing open positions
            var positions = Positions.FindAll(Label, SymbolName);
            bool hasBuyPosition = positions.Any(p => p.TradeType == TradeType.Buy);
            bool hasSellPosition = positions.Any(p => p.TradeType == TradeType.Sell);

            // Place Buy Stop at High if no Sell position exists (or no positions at all)
            // Actually, requirements say: "no need to place pending of the same direction of a current trade"
            // So if we have a Buy position, we DO NOT place a Buy Stop. We only place a Sell Stop.
            // If we have a Sell position, we DO NOT place a Sell Stop. We only place a Buy Stop.
            
            if (!hasBuyPosition)
            {
                PlaceStopOrder(TradeType.Buy, SymbolName, volume, high, Label);
            }

            if (!hasSellPosition)
            {
                PlaceStopOrder(TradeType.Sell, SymbolName, volume, low, Label);
            }
        }

        private void OnPositionOpened(PositionOpenedEventArgs args)
        {
            var position = args.Position;

            // Only manage positions opened by this bot
            if (position.Label != Label) return;

            // Close opposite positions
            var oppositeType = position.TradeType == TradeType.Buy ? TradeType.Sell : TradeType.Buy;
            var oppositePositions = Positions.FindAll(Label, SymbolName, oppositeType);

            foreach (var oppositePosition in oppositePositions)
            {
                ClosePosition(oppositePosition);
            }
        }

        protected override void OnStop()
        {
            // Close all open positions created by this bot
            foreach (var position in Positions.FindAll(Label, SymbolName))
            {
                ClosePosition(position);
            }

            // Cancel all pending orders created by this bot
            foreach (var order in PendingOrders)
            {
                if (order.Label == Label)
                {
                    CancelPendingOrder(order);
                }
            }
        }
    }
}
