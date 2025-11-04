// <copyright file="OptionsPanel.cs" company="algernon (K. Algernon A. Sheppard)">
// Copyright (c) algernon (K. Algernon A. Sheppard). All rights reserved.
// Licensed under the MIT license. See LICENSE.txt file in the project root for full license information.
// </copyright>
using AlgernonCommons;
using UnityEngine;

namespace EightyOne2
{
    using AlgernonCommons.UI;
    using ColossalFramework.UI;

    /// <summary>
    /// The mod's options panel.
    /// </summary>
    public class OptionsPanel : OptionsPanelBase
    {
        protected override void Setup()
        {
            UILabels.AddLabel(this, 5f, 5f,
                "Unlimited Outside Connections Revisited has been enabled");


            var status = UILabels.AddLabel(this, 5f, 25f,
                "Current loaded status is: " + (Loading.IsLoaded ? "loaded" : "unloaded (not in game)"));

            var refreshBtn = UIButtons.AddButton(this, 5f, 50f,
                text: "Refresh Connections", tooltip: "Refresh Connections");
            // Disallow refresh when not ingame
            refreshBtn.isEnabled = Loading.IsLoaded;
            refreshBtn.eventClicked += Refresh;
        private void Refresh(UIComponent component, UIMouseEventParameter eventparam)
        {
            Logging.KeyMessage("Clicked the Refresh button");
            try
            {
                RefreshConnections.RefreshAllConnections();
            }
            catch (System.Exception exception)
            {
                Logging.LogException(exception, "Refresh Connections");
            }
        }
    }
}