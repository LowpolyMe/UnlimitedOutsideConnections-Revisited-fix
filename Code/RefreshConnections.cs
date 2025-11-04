

using UnityEngine;

namespace EightyOne2
{
    using System.Collections.Generic;
    using AlgernonCommons;
    using ColossalFramework;
    using UOCRevisited;
    using UOCRevisited.Patches;
    
    /// <summary>
    /// Iterates through all outside connections and transport station AI buildings and creates new transport lines to and/or from them as appropriate.
    /// </summary>
    public class RefreshConnections
    {
         /// <summary>
        /// Manually refresh all stations' connection lines for all OutsideConnectionAI on the map.
        /// </summary>
        public static void RefreshAllConnections()
        {
            Logging.Message("Refreshing all connections...");
            BuildingManager bm = Singleton<BuildingManager>.instance;
            Building[] buffer = bm.m_buildings.m_buffer;

            // Collect all outside connections that are PublicTransport service.
            List<ushort> outsideConnections = new List<ushort>();
            for (ushort id = 1; id < buffer.Length; id++)
            {
                var info = buffer[id].Info;
                if (info?.m_buildingAI is OutsideConnectionAI && info.GetService() == ItemClass.Service.PublicTransport)
                {
                    if ((buffer[id].m_flags & Building.Flags.Created) != 0)
                    {
                        outsideConnections.Add(id);
                    }
                }
            }

            if (outsideConnections.Count == 0)
            {
                Logging.KeyMessage("RefreshAllConnections: no outside connections found");
                return;
            }

            // Make sure we only rebuild each station once, even if it matches multiple connections.
            HashSet<ushort> processedStations = new HashSet<ushort>();

            int stationRefreshes = 0;

            foreach (ushort connectionID in outsideConnections)
            {
                // Reuse existing helper to find stations compatible with this connection.
                IEnumerable<ushort> serviceBuildings = BuildingUtil.FindServiceBuildings(connectionID);

                foreach (ushort serviceID in serviceBuildings)
                {
                    if (!processedStations.Add(serviceID))
                    {
                        continue; // already refreshed this station
                    }

                    var info = buffer[serviceID].Info;
                    if (info?.GetAI() is TransportStationAI stationAI)
                    {
                        // Skip stations not ready to build lines.
                        if (stationAI.m_transportLineInfo == null ||
                            (buffer[serviceID].m_flags & Building.Flags.Downgrading) != 0)
                        {
                            continue;
                        }

                        // Mark as having IO and rebuild lines.
                        buffer[serviceID].m_flags |= Building.Flags.IncomingOutgoing;
                        TransportStationAIPatch.CreateConnectionLines(stationAI, serviceID, ref buffer[serviceID]);

                        // Force reconsideration of vehicles.
                        BuildingUtil.ReleaseOwnVehicles(serviceID);

                        stationRefreshes++;
                    }
                }
            }

            Logging.KeyMessage("RefreshAllConnections: refreshed ", stationRefreshes.ToString(), " station(s) from ",
                outsideConnections.Count.ToString(), " outside connection(s)");
        }
    }
}