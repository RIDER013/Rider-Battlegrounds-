extends Node2D

const ARENA := Rect2(70, 70, 1140, 580)
const PLAYER_SPEED := 330.0
const ROUND_TIME := 120.0

var player := Vector2(640, 360)
var rivals: Array[Vector2] = []
var orbs: Array[Vector2] = []
var elapsed := 0.0
var score := 0
var game_started := false
var game_over := false
var move_touch := Vector2.ZERO
var touch_origin := Vector2.ZERO
var status_text := "SURVIVE. COLLECT. OUTLAST."

func _ready() -> void:
	reset_game()

func reset_game() -> void:
	player = Vector2(640, 360)
	rivals.clear()
	orbs.clear()
	for i in range(7):
		rivals.append(Vector2(randf_range(170, 1110), randf_range(150, 570)))
	for i in range(12):
		orbs.append(Vector2(randf_range(130, 1150), randf_range(120, 600)))
	elapsed = 0.0
	score = 0
	game_started = false
	game_over = false
	status_text = "SURVIVE. COLLECT. OUTLAST."
	queue_redraw()

func _process(delta: float) -> void:
	if not game_started or game_over:
		queue_redraw()
		return
	elapsed += delta
	var direction := Input.get_vector("ui_left", "ui_right", "ui_up", "ui_down")
	if move_touch.length() > 0.12:
		direction = move_touch.normalized()
	player += direction * PLAYER_SPEED * delta
	player.x = clampf(player.x, ARENA.position.x + 18, ARENA.end.x - 18)
	player.y = clampf(player.y, ARENA.position.y + 18, ARENA.end.y - 18)

	for i in range(rivals.size()):
		var toward := (player - rivals[i]).normalized()
		rivals[i] += toward * (70.0 + float(i % 3) * 12.0) * delta
		if rivals[i].distance_to(player) < 34:
			status_text = "A RIVAL GOT TOO CLOSE!"
			game_over = true

	for i in range(orbs.size() - 1, -1, -1):
		if player.distance_to(orbs[i]) < 30:
			orbs.remove_at(i)
			score += 1
			status_text = "ENERGY +1"

	if elapsed >= ROUND_TIME or orbs.is_empty():
		game_over = true
		status_text = "ARENA COMPLETE!"
	if elapsed > 35.0 and player.distance_to(Vector2(640, 360)) > maxf(150.0, 540.0 - elapsed * 2.5):
		game_over = true
		status_text = "OUTSIDE THE SAFE ZONE!"
	queue_redraw()

func _input(event: InputEvent) -> void:
	if event is InputEventScreenTouch:
		if event.pressed:
			touch_origin = event.position
			if not game_started or game_over:
				if event.position.y > 420:
					reset_game()
					game_started = true
			else:
				move_touch = (event.position - Vector2(150, 570)).limit_length(110.0)
		else:
			move_touch = Vector2.ZERO
	elif event is InputEventScreenDrag and game_started and not game_over:
		if event.position.x < 430 and event.position.y > 350:
			move_touch = (event.position - Vector2(150, 570)).limit_length(110.0)
	elif event is InputEventKey and event.pressed and event.keycode == KEY_ENTER:
		if not game_started or game_over:
			reset_game()
			game_started = true

func _draw() -> void:
	draw_rect(Rect2(Vector2.ZERO, Vector2(1280, 720)), Color("#091321"))
	for x in range(0, 1280, 48):
		draw_line(Vector2(x, 0), Vector2(x, 720), Color(0.12, 0.2, 0.29, 0.35), 1.0)
	for y in range(0, 720, 48):
		draw_line(Vector2(0, y), Vector2(1280, y), Color(0.12, 0.2, 0.29, 0.35), 1.0)
	draw_rect(ARENA, Color("#14283a"), false, 5.0)
	var safe_radius := maxf(150.0, 540.0 - elapsed * 2.5)
	draw_arc(Vector2(640, 360), safe_radius, 0, TAU, 100, Color("#36d6c4"), 4.0)
	for orb in orbs:
		draw_circle(orb, 10, Color("#ffd166"))
		draw_circle(orb, 17, Color(1.0, 0.82, 0.4, 0.2))
	for rival in rivals:
		draw_circle(rival, 17, Color("#ff647c"))
		draw_circle(rival, 7, Color("#491d39"))
	draw_circle(player, 20, Color("#65a8ff"))
	draw_circle(player, 8, Color("#e9f4ff"))
	var font := ThemeDB.fallback_font
	draw_string(font, Vector2(70, 42), "RIDER  /  BATTLEGROUNDS", HORIZONTAL_ALIGNMENT_LEFT, -1, 25, Color("#e8f3ff"))
	draw_string(font, Vector2(1000, 42), "ENERGY  %02d" % score, HORIZONTAL_ALIGNMENT_RIGHT, 190, 22, Color("#ffd166"))
	draw_string(font, Vector2(70, 690), status_text, HORIZONTAL_ALIGNMENT_LEFT, -1, 20, Color("#b9d4e8"))
	if not game_started or game_over:
		draw_rect(Rect2(0, 0, 1280, 720), Color(0.01, 0.03, 0.07, 0.78))
		draw_string(font, Vector2(0, 270), "RIDER: BATTLEGROUNDS", HORIZONTAL_ALIGNMENT_CENTER, 1280, 52, Color("#f4f8ff"))
		var subtitle := "A stylized arena survival prototype"
		draw_string(font, Vector2(0, 325), subtitle, HORIZONTAL_ALIGNMENT_CENTER, 1280, 24, Color("#9bb8cf"))
		var action := "TAP TO PLAY" if not game_over else "ROUND ENDED  -  TAP TO RESTART"
		draw_string(font, Vector2(0, 420), action, HORIZONTAL_ALIGNMENT_CENTER, 1280, 30, Color("#36d6c4"))
		draw_string(font, Vector2(0, 470), "Move with the left side of the screen or arrow keys", HORIZONTAL_ALIGNMENT_CENTER, 1280, 18, Color("#c4d5e3"))
