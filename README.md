# EdgeFinder Breakout cBot

## Overview
The **EdgeFinder Breakout** is a cTrader cBot that implements a simple breakout strategy. It places pending Stop orders at the High and Low of the previous bar to catch price movements.

## Strategy Logic
1.  **Pending Orders**:
    -   At the start of each bar, the bot calculates the High and Low of the previous bar.
    -   It places a **Buy Stop** at the High and a **Sell Stop** at the Low.
    -   Pending orders are valid for only one bar. If not triggered, they are cancelled on the next bar.

2.  **Directional Logic**:
    -   If **NO** position is open, both Buy Stop and Sell Stop are placed.
    -   If a **Buy** position is open, **ONLY** a Sell Stop is placed (to reverse).
    -   If a **Sell** position is open, **ONLY** a Buy Stop is placed (to reverse).

3.  **Exit Strategy**:
    -   The strategy does not use fixed Stop Loss or Take Profit.
    -   Trades are exited when the opposite pending order is triggered (Stop and Reverse).

4.  **Safety**:
    -   When the cBot is stopped (e.g., end of backtest), all open positions and pending orders created by the bot are automatically closed/cancelled.

## Parameters
-   **Volume (Lots)**: The trading volume in lots for each trade.
-   **Label**: A unique identifier for the bot's orders (Default: "EdgeFinderBreakout").

## Installation
1.  Open cTrader.
2.  Go to the **Automate** tab.
3.  Create a new cBot or import this project.
4.  Build the solution.
