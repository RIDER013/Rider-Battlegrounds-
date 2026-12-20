using UnityEngine;

public sealed class MobileGameHUD : MonoBehaviour
{
    [SerializeField] private ThirdPersonMotor motor;
    [SerializeField] private TouchInputBridge touch;
    [SerializeField] private PlayerVitals vitals;
    [SerializeField] private RiderSkillController skills;
    [SerializeField] private SafeZoneController safeZone;
    [SerializeField] private MatchDirector matchDirector;

    private GUIStyle panelStyle;
    private GUIStyle textStyle;
    private GUIStyle buttonStyle;
    private int lastScreenWidth;
    private int lastScreenHeight;

    private void Awake()
    {
        if (motor == null) motor = FindFirstObjectByType<ThirdPersonMotor>();
        if (touch == null) touch = FindFirstObjectByType<TouchInputBridge>();
        if (vitals == null) vitals = FindFirstObjectByType<PlayerVitals>();
        if (skills == null) skills = FindFirstObjectByType<RiderSkillController>();
        if (safeZone == null) safeZone = FindFirstObjectByType<SafeZoneController>();
        if (matchDirector == null) matchDirector = FindFirstObjectByType<MatchDirector>();
    }

    private void Update()
    {
        if (touch == null) return;
        Vector2 move = Vector2.zero;
        float size = Mathf.Clamp(Screen.width * 0.105f, 58f, 92f);
        float gap = 8f;
        float left = 22f;
        float bottom = Screen.height - size * 2.65f;

        if (Input.GetMouseButton(0))
        {
            Vector2 p = Input.mousePosition;
            p.y = Screen.height - p.y;
            if (p.x >= left && p.x <= left + size * 3f && p.y >= bottom && p.y <= bottom + size * 2f)
            {
                if (p.x < left + size + gap) move.x = -1f;
                else if (p.x > left + size * 2f + gap) move.x = 1f;
                else if (p.y < bottom + size) move.y = 1f;
                else move.y = -1f;
            }
        }
        touch.SetMove(move);
    }

    private void OnGUI()
    {
        EnsureStyles();
        float scale = Mathf.Clamp(Screen.width / 900f, 0.72f, 1.25f);
        float pad = 14f * scale;
        float button = Mathf.Clamp(Screen.width * 0.105f, 58f, 92f);
        float gap = 8f * scale;
        float left = pad;
        float bottom = Screen.height - button * 2.65f;

        float hp = vitals != null ? vitals.Health : 100f;
        float energy = skills != null ? skills.Energy : 0f;
        string zoneText = safeZone == null ? "ZONE: --" : (safeZone.IsPlayerInside ? "ZONE: SAFE" : "ZONE: OUTSIDE");
        string matchText = matchDirector == null ? "OPPONENTS: --" : "OPPONENTS: " + matchDirector.RemainingOpponents;
        if (matchDirector != null && matchDirector.State == MatchDirector.MatchState.PlayerEliminated)
            matchText = "MATCH OVER";
        else if (matchDirector != null && matchDirector.State == MatchDirector.MatchState.Victory)
            matchText = "VICTORY";

        GUI.Box(new Rect(pad, pad, 230f * scale, 108f * scale), GUIContent.none, panelStyle);
        GUI.Label(new Rect(pad + 10f * scale, pad + 7f * scale, 190f * scale, 25f * scale),
            "RIDER  |  HP " + Mathf.CeilToInt(hp) + "   ENERGY " + Mathf.CeilToInt(energy), textStyle);
        GUI.Label(new Rect(pad + 10f * scale, pad + 39f * scale, 210f * scale, 25f * scale), zoneText, textStyle);
        GUI.Label(new Rect(pad + 10f * scale, pad + 69f * scale, 210f * scale, 25f * scale), matchText, textStyle);

        DrawMoveButton(new Rect(left + button + gap, bottom, button, button), "UP", Vector2.up);
        DrawMoveButton(new Rect(left, bottom + button + gap, button, button), "LEFT", Vector2.left);
        DrawMoveButton(new Rect(left + button + gap, bottom + button + gap, button, button), "DOWN", Vector2.down);
        DrawMoveButton(new Rect(left + (button + gap) * 2f, bottom + button + gap, button, button), "RIGHT", Vector2.right);

        float right = Screen.width - pad - button;
        DrawActionButton(new Rect(right, bottom + button + gap, button, button), "JUMP", () => { if (touch != null) touch.Jump(); });
        DrawActionButton(new Rect(right - button - gap, bottom, button, button), "DASH", () => { if (touch != null) touch.Dash(); });
        DrawActionButton(new Rect(right, bottom, button, button), "SHIELD", () => { if (touch != null) touch.Shield(); });
        DrawActionButton(new Rect(right - (button + gap) * 2f, bottom + button + gap, button, button), "EMP", () => { if (touch != null) touch.EMP(); });
        DrawActionButton(new Rect(right - (button + gap) * 2f, bottom, button, button), "BLAST", () => { if (touch != null) touch.EnergyBlast(); });

        Event e = Event.current;
        if (e != null && e.type == EventType.MouseDrag && e.mousePosition.x > Screen.width * 0.38f)
        {
            if (touch != null) touch.SetLook(new Vector2(e.delta.x, e.delta.y));
            e.Use();
        }
    }

    private void DrawMoveButton(Rect rect, string label, Vector2 direction)
    {
        if (GUI.RepeatButton(rect, label, buttonStyle))
            if (touch != null) touch.SetMove(direction);
    }

    private void DrawActionButton(Rect rect, string label, System.Action action)
    {
        if (GUI.Button(rect, label, buttonStyle)) action();
    }

    private void EnsureStyles()
    {
        if (panelStyle != null && lastScreenWidth == Screen.width && lastScreenHeight == Screen.height) return;
        lastScreenWidth = Screen.width;
        lastScreenHeight = Screen.height;
        panelStyle = new GUIStyle(GUI.skin.box);
        panelStyle.normal.background = Texture2D.grayTexture;
        panelStyle.normal.textColor = Color.white;
        textStyle = new GUIStyle(GUI.skin.label);
        textStyle.fontSize = Mathf.Clamp(Screen.width / 42, 13, 21);
        textStyle.fontStyle = FontStyle.Bold;
        textStyle.normal.textColor = Color.white;
        buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fontSize = Mathf.Clamp(Screen.width / 55, 11, 18);
        buttonStyle.fontStyle = FontStyle.Bold;
        buttonStyle.normal.textColor = Color.white;
    }
}
