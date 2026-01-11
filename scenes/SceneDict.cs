using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BobAndApe.scenes
{
    public static class SceneDict
    {
        private static readonly string UI_DIR = "res://scenes/uis";
        private static readonly string AREA_DIR = "res://scenes/areas/dummy";

        public enum GameScenes
        {
            LoginMenu,
            ExampleLobby,
            ExampleBossArena
        }

        public static string GameSceneTSCN(GameScenes scene)
        {
            if (Scenes.TryGetValue(scene, out string value))
            {
                return value;
            }
            return "SCENE NOT REGISTERED SceneDict";
        }

        private static Dictionary<GameScenes, string> Scenes = new Dictionary<GameScenes, string>
        {
            { GameScenes.LoginMenu, $"{UI_DIR}/login_menu.tscn" },
            { GameScenes.ExampleLobby, $"{UI_DIR}/example_scene_load.tscn" },
            { GameScenes.ExampleBossArena, $"{AREA_DIR}/boss_room.tscn" },
        };
    }
}
