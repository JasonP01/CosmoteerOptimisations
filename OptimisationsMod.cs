using System;
using System.Linq;
using Halfling.Logging;

namespace CosmoteerOptimisations;

public static class OptimisationsMod
{
    public static void GameLoadInitializer()
    {
        // The server mod has all of this built in.
        if (AppDomain.CurrentDomain.GetAssemblies().Any(a => a.GetName().Name == "CosmoteerServer"))
        {
            Logger.Log("[optimisations] the server mod is loaded, leaving everything to it");
            return;
        }
        Patches.Apply("pt.cosmoteer_optimisations", "optimisations");
    }
}
