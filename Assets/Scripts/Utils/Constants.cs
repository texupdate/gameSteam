using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Constantes e valores globais do jogo
/// </summary>
public static class Constants
{
    // Resolução
    public const int SCREEN_WIDTH = 1920;
    public const int SCREEN_HEIGHT = 1080;
    public const int FPS = 60;

    // Tile
    public const float TILE_WIDTH = 64f;
    public const float TILE_HEIGHT = 32f;

    // Velocidade
    public const float PLAYER_SPEED = 5f;
    public const float CAMERA_FOLLOW_SPEED = 5f;

    // Mundos
    public enum WorldType { Medieval, Modern, Futuristic }

    // Tags
    public const string PLAYER_TAG = "Player";
    public const string ENEMY_TAG = "Enemy";
    public const string PORTAL_TAG = "Portal";
    public const string SACRED_PLACE_TAG = "SacredPlace";
    public const string NPC_TAG = "NPC";

    // Layers
    public const int PLAYER_LAYER = 7;
    public const int ENEMY_LAYER = 8;
    public const int OBSTACLE_LAYER = 9;
}