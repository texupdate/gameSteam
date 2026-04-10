using UnityEngine;

/// <summary>
/// Conversor de coordenadas isométricas
/// Converte entre coordenadas do mundo (XY) e coordenadas da tela (Screen Space)
/// </summary>
public static class IsometricConverter
{
    public static Vector3 WorldToScreen(Vector3 worldPosition)
    {
        float x = worldPosition.x;
        float y = worldPosition.y;

        float screenX = (x - y) * (Constants.TILE_WIDTH / 2f);
        float screenY = (x + y) * (Constants.TILE_HEIGHT / 2f);

        return new Vector3(screenX, screenY, worldPosition.z);
    }

    public static Vector3 ScreenToWorld(Vector3 screenPosition)
    {
        float screenX = screenPosition.x;
        float screenY = screenPosition.y;

        float worldX = (screenX / (Constants.TILE_WIDTH / 2f) + screenY / (Constants.TILE_HEIGHT / 2f)) / 2f;
        float worldY = (screenY / (Constants.TILE_HEIGHT / 2f) - screenX / (Constants.TILE_WIDTH / 2f)) / 2f;

        return new Vector3(worldX, worldY, screenPosition.z);
    }

    /// <summary>
    /// Calcula a distância entre dois pontos no mundo isométrico
    /// </summary>
    public static float Distance(Vector3 a, Vector3 b)
    {
        return Vector3.Distance(a, b);
    }

    /// <summary>
    /// Retorna a direção normalizad entre dois pontos
    /// </summary>
    public static Vector3 Direction(Vector3 from, Vector3 to)
    {
        return (to - from).normalized;
    }

    /// <summary>
    /// Desenha um tile isométrico para debug
    /// </summary>
    public static void DrawTileGizmo(Vector3 worldPos, Color color)
    {
        Vector3 screenPos = WorldToScreen(worldPos);
        Vector3[] points = new Vector3[4];

        points[0] = screenPos + new Vector3(-Constants.TILE_WIDTH / 2, 0, 0); // Top
        points[1] = screenPos + new Vector3(0, Constants.TILE_HEIGHT / 2, 0); // Right
        points[2] = screenPos + new Vector3(Constants.TILE_WIDTH / 2, 0, 0); // Bottom
        points[3] = screenPos + new Vector3(0, -Constants.TILE_HEIGHT / 2, 0); // Left

        Gizmos.color = color;
        for (int i = 0; i < 4; i++)
        {
            Gizmos.DrawLine(points[i], points[(i + 1) % 4]);
        }
    }
}