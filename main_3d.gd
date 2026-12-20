extends Node3D

const LANE_X := [-7.0, 0.0, 7.0]
const LANE_COLORS := [Color("#39aaff"), Color("#e6ad43"), Color("#ff526b")]
const MAX_CORE := 1000.0

var current_lane := 1
var player_hp := 100.0
var core_hp := 1000.0
var wave := 1
var drones_remaining := 12
var elapsed := 0.0
var started := false
var finished := false
var special_cooldown := 0.0
var dodge_cooldown := 0.0
var player_root: Node3D
var camera_node: Camera3D
var lobby_root: Control
var sound_enabled := true
var torch_lights: Array[OmniLight3D] = []
var drone_nodes: Array[Node3D] = []
var hud: CanvasLayer
var title_label: Label
var wave_label: Label
var core_bar: ProgressBar
var hp_bar: ProgressBar
var lane_label: Label
var status_label: Label
var special_button: Button
var dodge_button: Button

func _ready() -> void:
	_build_world()
	_build_player()
	_build_drones()
	_build_lobby()

func _process(delta: float) -> void:
	elapsed += delta
	if camera_node:
		camera_node.position.x = sin(elapsed * 0.16) * 3.0
		camera_node.position.y = 24.5 + sin(elapsed * 0.11) * 0.7
		camera_node.look_at(Vector3(0, 5.0, -8.0), Vector3.UP)
	for i in range(torch_lights.size()):
		if is_instance_valid(torch_lights[i]):
			torch_lights[i].light_energy = 1.8 + sin(elapsed * (5.0 + float(i))) * 0.35 + randf() * 0.18
	special_cooldown = maxf(0.0, special_cooldown - delta)
	dodge_cooldown = maxf(0.0, dodge_cooldown - delta)
	if player_root:
		var target_x: float = LANE_X[current_lane]
		player_root.position.x = lerpf(player_root.position.x, target_x, minf(1.0, delta * 7.0))
		player_root.position.y = 0.18 + sin(elapsed * 3.0) * 0.08
	for i in range(drone_nodes.size()):
		var drone := drone_nodes[i]
		if is_instance_valid(drone):
			drone.position.y = 1.2 + sin(elapsed * 2.0 + float(i)) * 0.25
			drone.position.x += sin(elapsed * 0.7 + float(i) * 2.0) * delta * 0.15
	_update_hud()

func _build_world() -> void:
	var env := WorldEnvironment.new()
	var environment := Environment.new()
	environment.background_mode = Environment.BG_SKY
	var sky := Sky.new()
	var sky_mat := ProceduralSkyMaterial.new()
	sky_mat.sky_top_color = Color("#111a2c")
	sky_mat.sky_horizon_color = Color("#7b5140")
	sky_mat.ground_bottom_color = Color("#090d17")
	sky_mat.ground_horizon_color = Color("#352c31")
	sky.sky_material = sky_mat
	environment.sky = sky
	environment.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
	environment.ambient_light_color = Color("#75829a")
	environment.ambient_light_energy = 0.55
	environment.tonemap_mode = Environment.TONE_MAPPER_FILMIC
	environment.glow_enabled = true
	environment.glow_intensity = 0.7
	environment.fog_enabled = true
	environment.fog_light_color = Color("#4a3b42")
	environment.fog_density = 0.012
	env.environment = environment
	add_child(env)

	var sun := DirectionalLight3D.new()
	sun.rotation_degrees = Vector3(-48, -25, 0)
	sun.light_color = Color("#d9b58b")
	sun.light_energy = 0.8
	sun.shadow_enabled = true
	add_child(sun)
	var fill := OmniLight3D.new()
	fill.position = Vector3(0, 10, -23)
	fill.light_color = Color("#e3a84c")
	fill.light_energy = 5.0
	fill.omni_range = 38.0
	add_child(fill)

	var ground := _mesh(PlaneMesh.new(), Color("#20232b"), Vector3(0, -0.35, -4), Vector3(1, 1, 1))
	ground.scale = Vector3(2.6, 1, 4.0)
	add_child(ground)
	for lane in range(3):
		var x: float = LANE_X[lane]
		var road := _mesh(BoxMesh.new(), Color("#30313a"), Vector3(x, -0.18, -2), Vector3(5.5, 0.25, 43))
		add_child(road)
		for side in [-1.0, 1.0]:
			var strip := _mesh(BoxMesh.new(), LANE_COLORS[lane], Vector3(x + side * 2.55, 0.02, -2), Vector3(0.09, 0.07, 43))
			add_child(strip)
			var glow := OmniLight3D.new()
			glow.position = Vector3(x + side * 2.5, 0.35, -5)
			glow.light_color = LANE_COLORS[lane]
			glow.light_energy = 1.8
			glow.omni_range = 7.0
			add_child(glow)
		for z in range(-22, 18, 4):
			var dash := _mesh(BoxMesh.new(), LANE_COLORS[lane].lightened(0.25), Vector3(x, 0.0, float(z)), Vector3(0.12, 0.06, 1.4))
			add_child(dash)

	# Uneven rocky shoulders and scattered arena debris.
	for i in range(34):
		var rock := _mesh(SphereMesh.new(), Color("#48444a"), Vector3(randf_range(-17, 17), randf_range(-0.1, 0.25), randf_range(-22, 18)), Vector3(randf_range(0.35, 1.25), randf_range(0.25, 0.8), randf_range(0.4, 1.4)))
		rock.rotation_degrees = Vector3(randf_range(-15, 15), randf_range(0, 180), randf_range(-12, 12))
		add_child(rock)
	for i in range(8):
		var barricade := _mesh(BoxMesh.new(), Color("#51443b"), Vector3(randf_range(-15, 15), 0.55, randf_range(-18, 14)), Vector3(randf_range(1.5, 3.2), 1.1, 0.35))
		barricade.rotation_degrees.y = randf_range(-25, 25)
		add_child(barricade)
		var crater := _mesh(CylinderMesh.new(), Color("#11151c"), Vector3(randf_range(-15, 15), -0.19, randf_range(-20, 16)), Vector3(randf_range(1.2, 2.3), 0.08, randf_range(1.2, 2.3)))
		add_child(crater)

	_build_palace()

	camera_node = Camera3D.new()
	camera_node.position = Vector3(0, 25, 29)
	camera_node.fov = 52.0
	camera_node.current = true
	add_child(camera_node)
	camera_node.look_at(Vector3(0, 5.0, -8.0), Vector3.UP)

func _build_palace() -> void:
	var base := _mesh(BoxMesh.new(), Color("#28232a"), Vector3(0, 3.2, -28), Vector3(25, 7, 5))
	add_child(base)
	for x in [-10.0, -5.0, 5.0, 10.0]:
		var tower := _mesh(CylinderMesh.new(), Color("#4a3a2c"), Vector3(x, 8.0, -29), Vector3(3.1, 10.0, 3.1))
		add_child(tower)
		var spire := _mesh(ConeMesh.new(), Color("#9a7139"), Vector3(x, 14.0, -29), Vector3(2.7, 4.5, 2.7))
		add_child(spire)
		var cap := _mesh(SphereMesh.new(), Color("#e2b55b"), Vector3(x, 16.3, -29), Vector3(0.45, 0.65, 0.45))
		add_child(cap)
		var tower_light := OmniLight3D.new()
		tower_light.position = Vector3(x, 7.0, -26.8)
		tower_light.light_color = Color("#f3b64e")
		tower_light.light_energy = 2.0
		tower_light.omni_range = 8.0
		add_child(tower_light)
		# Decorative vertical beacon columns, not weapons.
		var beacon := _mesh(CylinderMesh.new(), Color(0.9, 0.55, 0.18, 0.45), Vector3(x, 1.4, -23), Vector3(0.12, 12.0, 0.12))
		add_child(beacon)
	for x in range(-11, 12, 2):
		var battlement := _mesh(BoxMesh.new(), Color("#77603f"), Vector3(float(x), 7.2, -25.1), Vector3(1.0, 1.4, 1.0))
		add_child(battlement)
	for x in [-3.0, 3.0]:
		var arch_pillar := _mesh(CylinderMesh.new(), Color("#b18a4c"), Vector3(x, 4.0, -24.8), Vector3(0.75, 8.0, 0.75))
		add_child(arch_pillar)
	var gate := _mesh(BoxMesh.new(), Color("#d69a39"), Vector3(0, 3.1, -25.0), Vector3(5.2, 5.8, 0.35))
	add_child(gate)
	var gate_glow := OmniLight3D.new()
	gate_glow.position = Vector3(0, 3.0, -21.5)
	gate_glow.light_color = Color("#ffbf55")
	gate_glow.light_energy = 7.0
	gate_glow.omni_range = 15.0
	add_child(gate_glow)
	for x in [-7.0, 7.0]:
		var window := _mesh(BoxMesh.new(), Color("#f5b84e"), Vector3(x, 4.7, -25.0), Vector3(1.0, 2.8, 0.22))
		add_child(window)

	# Warm torch sconces and drifting atmospheric smoke for the lobby shot.
	for x in [-13.0, -8.0, 8.0, 13.0]:
		var torch_base := _mesh(CylinderMesh.new(), Color("#6b4828"), Vector3(x, 1.5, -21.5), Vector3(0.28, 1.2, 0.28))
		add_child(torch_base)
		var flame := _mesh(SphereMesh.new(), Color("#ffb34c"), Vector3(x, 2.35, -21.5), Vector3(0.24, 0.48, 0.24))
		var flame_mat := StandardMaterial3D.new()
		flame_mat.albedo_color = Color("#ff9b38")
		flame_mat.emission_enabled = true
		flame_mat.emission = Color("#ff7a25")
		flame_mat.emission_energy_multiplier = 2.5
		flame.material_override = flame_mat
		add_child(flame)
		var torch_light := OmniLight3D.new()
		torch_light.position = Vector3(x, 2.5, -20.8)
		torch_light.light_color = Color("#ff9b43")
		torch_light.light_energy = 1.8
		torch_light.omni_range = 8.0
		add_child(torch_light)
		torch_lights.append(torch_light)

	var smoke := CPUParticles3D.new()
	smoke.position = Vector3(0, 3.0, -22.0)
	smoke.amount = 42
	smoke.lifetime = 7.0
	smoke.emission_shape = CPUParticles3D.EMISSION_SHAPE_BOX
	smoke.emission_box_extents = Vector3(12.0, 0.5, 2.0)
	smoke.direction = Vector3(0.2, 1.0, 0.0)
	smoke.spread = 28.0
	smoke.gravity = Vector3(0.0, 0.12, 0.0)
	smoke.initial_velocity_min = 0.25
	smoke.initial_velocity_max = 0.7
	smoke.scale_amount_min = 0.7
	smoke.scale_amount_max = 1.8
	smoke.color = Color(0.42, 0.43, 0.48, 0.16)
	var smoke_mesh := SphereMesh.new()
	smoke_mesh.radius = 0.55
	smoke_mesh.height = 1.1
	smoke.mesh = smoke_mesh
	smoke.emitting = true
	add_child(smoke)

func _build_player() -> void:
	player_root = Node3D.new()
	player_root.position = Vector3(LANE_X[current_lane], 0.2, 10)
	add_child(player_root)
	_add_part(player_root, BoxMesh.new(), Color("#34475a"), Vector3(0, 1.2, 0), Vector3(1.7, 1.8, 1.0))
	_add_part(player_root, SphereMesh.new(), Color("#6e8495"), Vector3(0, 2.35, -0.05), Vector3(0.95, 0.75, 0.85))
	_add_part(player_root, SphereMesh.new(), Color("#52d9ff"), Vector3(0, 2.38, -0.49), Vector3(0.65, 0.22, 0.16))
	_add_part(player_root, SphereMesh.new(), Color("#f1b84f"), Vector3(0, 1.2, -0.57), Vector3(0.48, 0.55, 0.18))
	for side in [-1.0, 1.0]:
		_add_part(player_root, CylinderMesh.new(), Color("#a7b3bd"), Vector3(side * 0.92, 1.7, -0.12), Vector3(0.26, 1.15, 0.26))
		_add_part(player_root, BoxMesh.new(), Color("#526879"), Vector3(side * 0.58, 0.35, 0), Vector3(0.55, 0.8, 0.7))
	var core_light := OmniLight3D.new()
	core_light.position = Vector3(0, 1.7, -0.7)
	core_light.light_color = Color("#51d9ff")
	core_light.light_energy = 1.5
	core_light.omni_range = 4.0
	player_root.add_child(core_light)

func _build_drones() -> void:
	for i in range(12):
		var drone := Node3D.new()
		drone.position = Vector3(LANE_X[i % 3] + randf_range(-1.0, 1.0), 1.2, -17.0 - float(i / 3) * 2.0)
		add_child(drone)
		_add_part(drone, SphereMesh.new(), Color("#b7c3cf"), Vector3.ZERO, Vector3(0.75, 0.45, 0.85))
		_add_part(drone, SphereMesh.new(), Color("#e8ae4d"), Vector3(0, 0, -0.48), Vector3(0.22, 0.16, 0.16))
		for side in [-1.0, 1.0]:
			_add_part(drone, BoxMesh.new(), Color("#596b7a"), Vector3(side * 0.75, 0, 0), Vector3(0.7, 0.1, 0.28))
		drone_nodes.append(drone)

func _build_lobby() -> void:
	var layer := CanvasLayer.new()
	add_child(layer)
	lobby_root = Control.new()
	lobby_root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	layer.add_child(lobby_root)

	var title := Label.new()
	title.text = "GOLDEN CITADEL"
	title.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	title.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	title.anchor_left = 0.12
	title.anchor_right = 0.88
	title.anchor_top = 0.18
	title.anchor_bottom = 0.30
	title.add_theme_font_size_override("font_size", 46)
	title.add_theme_color_override("font_color", Color("#f4d18a"))
	title.add_theme_color_override("font_shadow_color", Color(0.02, 0.015, 0.01, 0.95))
	title.add_theme_constant_override("shadow_offset_x", 3)
	title.add_theme_constant_override("shadow_offset_y", 4)
	lobby_root.add_child(title)

	var play := Button.new()
	play.text = "PLAY"
	play.anchor_left = 0.5
	play.anchor_right = 0.5
	play.anchor_top = 0.68
	play.anchor_bottom = 0.68
	play.offset_left = -105
	play.offset_right = 105
	play.offset_top = -30
	play.offset_bottom = 30
	play.add_theme_font_size_override("font_size", 24)
	var play_style := StyleBoxFlat.new()
	play_style.bg_color = Color("#a8752d")
	play_style.border_color = Color("#f6d58d")
	play_style.set_border_width_all(2)
	play_style.corner_radius_top_left = 12
	play_style.corner_radius_top_right = 12
	play_style.corner_radius_bottom_left = 12
	play_style.corner_radius_bottom_right = 12
	play_style.shadow_color = Color(1.0, 0.66, 0.2, 0.45)
	play_style.shadow_size = 14
	play.add_theme_stylebox_override("normal", play_style)
	var play_hover := play_style.duplicate()
	play_hover.bg_color = Color("#c18b3d")
	play.add_theme_stylebox_override("hover", play_hover)
	play.add_theme_color_override("font_color", Color("#fff1cf"))
	play.pressed.connect(_start_run)
	lobby_root.add_child(play)

	var sound := Button.new()
	sound.text = "♫"
	sound.tooltip_text = "Toggle sound"
	sound.anchor_left = 1.0
	sound.anchor_right = 1.0
	sound.anchor_top = 1.0
	sound.anchor_bottom = 1.0
	sound.offset_left = -66
	sound.offset_right = -18
	sound.offset_top = -66
	sound.offset_bottom = -18
	sound.add_theme_font_size_override("font_size", 23)
	sound.add_theme_color_override("font_color", Color("#f5d99d"))
	sound.pressed.connect(_toggle_sound.bind(sound))
	lobby_root.add_child(sound)

func _toggle_sound(button: Button) -> void:
	sound_enabled = not sound_enabled
	var master := AudioServer.get_bus_index("Master")
	if master >= 0:
		AudioServer.set_bus_mute(master, not sound_enabled)
	button.text = "♫" if sound_enabled else "♪̸"

func _build_hud() -> void:
	hud = CanvasLayer.new()
	add_child(hud)
	var root := Control.new()
	root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	hud.add_child(root)

	wave_label = _label(root, "WAVE 1 / 10\nDRONES: 12", Vector2(22, 18), Vector2(230, 64), 17, Color("#eaf1fa"))
	title_label = _label(root, "DARK GOLD PALACE  •  CORE 1000 / 1000", Vector2(360, 12), Vector2(560, 30), 17, Color("#f4c66f"))
	core_bar = _bar(root, Vector2(440, 46), Vector2(400, 15), Color("#d9a342"))
	var mini := Panel.new()
	mini.position = Vector2(20, 510)
	mini.size = Vector2(180, 165)
	mini.modulate = Color(0.8, 0.9, 1, 0.9)
	root.add_child(mini)
	_label(mini, "TACTICAL MAP", Vector2(10, 5), Vector2(160, 22), 12, Color("#e9eef6"))
	for i in range(3):
		var lane_bar := ColorRect.new()
		lane_bar.position = Vector2(28 + i * 42, 38)
		lane_bar.size = Vector2(25, 85)
		lane_bar.color = LANE_COLORS[i]
		lane_bar.modulate.a = 0.7
		mini.add_child(lane_bar)
	_label(mini, "PLAYER HP", Vector2(10, 128), Vector2(150, 16), 11, Color("#dbe7f4"))
	hp_bar = _bar(mini, Vector2(10, 145), Vector2(155, 10), Color("#49c78a"))
	lane_label = _label(root, "‹ LEFT     FRONT     RIGHT ›", Vector2(420, 625), Vector2(440, 40), 19, Color("#f2e3c4"))
	status_label = _label(root, "CORE STABILIZATION RUN", Vector2(470, 76), Vector2(340, 26), 13, Color("#a9bacb"))
	_button(root, "‹ LEFT", Vector2(410, 570), Vector2(105, 42), func(): _switch_lane(-1))
	_button(root, "FRONT", Vector2(525, 570), Vector2(105, 42), func(): _switch_to(1))
	_button(root, "RIGHT ›", Vector2(640, 570), Vector2(105, 42), func(): _switch_lane(1))
	special_button = _button(root, "PULSE", Vector2(950, 555), Vector2(90, 62), _use_special)
	dodge_button = _button(root, "DASH", Vector2(1050, 555), Vector2(90, 62), _use_dodge)

func _label(parent: Control, value: String, pos: Vector2, size: Vector2, font_size: int, color: Color) -> Label:
	var label := Label.new()
	label.text = value
	label.position = pos
	label.size = size
	label.add_theme_font_size_override("font_size", font_size)
	label.add_theme_color_override("font_color", color)
	parent.add_child(label)
	return label

func _bar(parent: Control, pos: Vector2, size: Vector2, fill_color: Color) -> ProgressBar:
	var bar := ProgressBar.new()
	bar.position = pos
	bar.size = size
	bar.max_value = 100.0
	bar.value = 100.0
	bar.show_percentage = false
	var fill := StyleBoxFlat.new()
	fill.bg_color = fill_color
	fill.corner_radius_top_left = 5
	fill.corner_radius_top_right = 5
	fill.corner_radius_bottom_left = 5
	fill.corner_radius_bottom_right = 5
	bar.add_theme_stylebox_override("fill", fill)
	var bg := StyleBoxFlat.new()
	bg.bg_color = Color("#202b39")
	bar.add_theme_stylebox_override("background", bg)
	parent.add_child(bar)
	return bar

func _button(parent: Control, value: String, pos: Vector2, size: Vector2, callback: Callable) -> Button:
	var button := Button.new()
	button.text = value
	button.position = pos
	button.size = size
	button.add_theme_font_size_override("font_size", 15)
	button.pressed.connect(callback)
	parent.add_child(button)
	return button

func _add_part(parent: Node3D, mesh: PrimitiveMesh, color: Color, pos: Vector3, scale_value: Vector3) -> void:
	var instance := MeshInstance3D.new()
	instance.mesh = mesh
	var material := StandardMaterial3D.new()
	material.albedo_color = color
	material.metallic = 0.65
	material.roughness = 0.32
	instance.material_override = material
	instance.position = pos
	instance.scale = scale_value
	parent.add_child(instance)

func _mesh(mesh: PrimitiveMesh, color: Color, pos: Vector3, scale_value: Vector3) -> MeshInstance3D:
	var instance := MeshInstance3D.new()
	instance.mesh = mesh
	var material := StandardMaterial3D.new()
	material.albedo_color = color
	material.metallic = 0.35
	material.roughness = 0.58
	instance.material_override = material
	instance.position = pos
	instance.scale = scale_value
	return instance

func _switch_lane(direction: int) -> void:
	_switch_to(clampi(current_lane + direction, 0, 2))

func _switch_to(lane: int) -> void:
	current_lane = clampi(lane, 0, 2)
	lane_label.text = ["‹ LEFT     [FRONT]     RIGHT ›", "LEFT     [FRONT]     RIGHT", "LEFT     FRONT     [RIGHT] ›"][current_lane]

func _use_special() -> void:
	if special_cooldown <= 0.0 and started:
		special_cooldown = 8.0
		player_hp = minf(100.0, player_hp + 12.0)
		status_label.text = "ENERGY SHIELD RESTORED  +12 HP"

func _use_dodge() -> void:
	if dodge_cooldown <= 0.0 and started:
		dodge_cooldown = 3.0
		status_label.text = "PHASE DASH ACTIVATED"

func _start_run() -> void:
	if started:
		return
	started = true
	if lobby_root and is_instance_valid(lobby_root):
		lobby_root.get_parent().queue_free()
	_build_hud()
	_update_hud()
	status_label.text = "REACH THE PALACE AND STABILIZE ITS CORE"

func _update_hud() -> void:
	if core_bar:
		core_bar.value = core_hp / MAX_CORE * 100.0
	if hp_bar:
		hp_bar.value = player_hp
	if wave_label:
		wave_label.text = "WAVE %d / 10\nDRONES: %d" % [wave, drones_remaining]
	if title_label:
		title_label.text = "DARK GOLD PALACE  •  CORE %d / %d" % [int(core_hp), int(MAX_CORE)]
	if special_button:
		special_button.text = "PULSE" if special_cooldown <= 0.0 else "PULSE %.1f" % special_cooldown
	if dodge_button:
		dodge_button.text = "DASH" if dodge_cooldown <= 0.0 else "DASH %.1f" % dodge_cooldown

func _unhandled_input(event: InputEvent) -> void:
	if event is InputEventKey and event.pressed and not event.echo:
		match event.keycode:
			KEY_A, KEY_LEFT:
				_switch_lane(-1)
			KEY_D, KEY_RIGHT:
				_switch_lane(1)
			KEY_Q:
				_use_special()
			KEY_SHIFT:
				_use_dodge()
			KEY_ENTER:
				if not started:
					_start_run()
