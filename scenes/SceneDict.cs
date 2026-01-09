using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BobAndApe.scenes
{
    public static class SceneDict
    {
        private static readonly string UI_DIR = "res://scenes/uis/";
        private static readonly string AREA_DIR = "res://scenes/areas/";

        public enum GameScenes
        {
            LoginMenu,
            ExampleLobby,
            ExampleBossArena
        }

        public static string GameSceneTSCN(GameScenes scene)
        {
            if (Scenes.ContainsKey(scene))
            {
                return Scenes[scene];
            }
            return "SCENE NOT REGISTERED SceneDict";
        }

        private static Dictionary<GameScenes, string> Scenes = new Dictionary<GameScenes, string>
        {
            { GameScenes.LoginMenu, $"{UI_DIR}login_menu.tscn" },
            { GameScenes.ExampleLobby, $"{UI_DIR}example_scene_load.tscn" },
            { GameScenes.ExampleBossArena, $"{AREA_DIR}example_area.tscn" },
        };
    }
}
