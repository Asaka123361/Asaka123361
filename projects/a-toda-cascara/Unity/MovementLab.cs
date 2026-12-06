using UnityEngine;

namespace ATodaCascara.MovementSample
{
    // Runtime-only scenery. The scene can be regenerated without writing any assets.
    public sealed class MovementLab : MonoBehaviour
    {
        private Sprite tile, shell;
        private Texture2D shellTexture;
        private EggMotor motor;
        private Transform visual;
        private Camera view;

        private void Start()
        {
            view = Camera.main;
            view.clearFlags = CameraClearFlags.SolidColor;
            view.backgroundColor = new Color32(12, 31, 44, 255);
            view.orthographic = true;

            tile = MakeSprite(Texture2D.whiteTexture, Texture2D.whiteTexture.width);
            // The ledges end at x = 0 and start at x = 3, matching the tutorial gap width.
            Platform(-7f, 14f);
            Platform(8f, 10f);

            var player = new GameObject("Egg");
            player.transform.SetParent(transform, false);
            player.transform.position = new Vector3(-10f, 0.55f, 0f);
            var body = player.AddComponent<Rigidbody2D>();
            body.gravityScale = 3f;
            body.freezeRotation = true;
            player.AddComponent<CapsuleCollider2D>().size = new Vector2(0.7f, 1f);
            motor = player.AddComponent<EggMotor>();

            shellTexture = DrawEgg();
            shell = MakeSprite(shellTexture, shellTexture.height);
            visual = new GameObject("Rolling visual").transform;
            visual.SetParent(player.transform, false);
            visual.gameObject.AddComponent<SpriteRenderer>().sprite = shell;
        }

        private void Platform(float x, float width)
        {
            var platform = new GameObject("Platform");
            platform.transform.SetParent(transform, false);
            platform.transform.position = new Vector3(x, -0.5f, 0f);
            platform.transform.localScale = new Vector3(width, 1f, 1f);
            platform.AddComponent<BoxCollider2D>().size = Vector2.one;
            var renderer = platform.AddComponent<SpriteRenderer>();
            renderer.sprite = tile;
            renderer.color = new Color32(43, 184, 161, 255);
        }

        private static Sprite MakeSprite(Texture2D texture, float pixelsPerUnit)
        {
            var rect = new Rect(0, 0, texture.width, texture.height);
            return Sprite.Create(texture, rect, Vector2.one * 0.5f, pixelsPerUnit, 0, SpriteMeshType.FullRect);
        }

        private static Texture2D DrawEgg()
        {
            var texture = new Texture2D(28, 40, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Point;
            for (int y = 0; y < texture.height; y++)
            for (int x = 0; x < texture.width; x++)
            {
                float v = (y - 19.5f) / 20f;
                float u = (x - 13.5f) / (14f - 2f * v);
                Color color = u * u + v * v < 1f ? new Color(1f, 0.91f, 0.75f) : Color.clear;
                if (y >= 20 && y <= 24 && (Mathf.Abs(x - 9) <= 1 || Mathf.Abs(x - 19) <= 1))
                    color = Color.black;
                texture.SetPixel(x, y, color);
            }
            texture.Apply();
            return texture;
        }

        private void LateUpdate()
        {
            // Keep the whole course visible even when resizing the Game view.
            view.orthographicSize = Mathf.Max(5f, 15f / view.aspect);
            visual.localRotation = Quaternion.Euler(0f, 0f, -120f * motor.Distance);
        }

        private void OnGUI()
        {
            if (motor == null) return;
            GUI.Label(new Rect(14, 10, Screen.width - 28, 40),
                "A / D or arrows: move     Shift: roll     Space: jump     R: restart");
            GUI.Label(new Rect(14, 52, Screen.width - 28, 35),
                $"Horizontal speed: {motor.Speed:F1} units/s     Grounded: {motor.Grounded}");
        }

        private void OnDestroy()
        {
            if (tile != null) Destroy(tile);
            if (shell != null) Destroy(shell);
            if (shellTexture != null) Destroy(shellTexture);
        }
    }
}
