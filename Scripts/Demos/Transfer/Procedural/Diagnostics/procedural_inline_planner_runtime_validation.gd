extends SceneTree

const DEMO_SCENE := "res://PRRR_Arm/Procedural_transfer_Demo/procedural_transfer_demo.tscn"
const MODE_LEGACY := 0
const MODE_OPTIMIZED := 1

func _init() -> void:
	call_deferred("_run")

func _run() -> void:
	Engine.time_scale = 4.0
	var packed: PackedScene = load(DEMO_SCENE)
	if packed == null:
		_fail("could not load %s" % DEMO_SCENE)
		return

	var scene: Node = packed.instantiate()
	root.add_child(scene)
	await process_frame

	var run_button := scene.get_node_or_null("CanvasLayer/ControlPanel/RunButton") as Button
	var auto_loop := scene.get_node_or_null("CanvasLayer/ControlPanel/AutoLoopButton") as CheckButton
	var side_slider := scene.get_node_or_null("CanvasLayer/ControlPanel/StationSideSlider") as HSlider
	var axis_slider := scene.get_node_or_null("CanvasLayer/ControlPanel/AxisDistanceSlider") as HSlider
	var offset_slider := scene.get_node_or_null("CanvasLayer/ControlPanel/LateralOffsetSlider") as HSlider
	var inline_slider := scene.get_node_or_null("CanvasLayer/ControlPanel/InlineStrokeSlider") as HSlider
	var speed_slider := scene.get_node_or_null("CanvasLayer/ControlPanel/MotionSpeedSlider") as HSlider
	var phase_label := scene.get_node_or_null("CanvasLayer/ControlPanel/PhaseLabel") as Label
	var joint2 := scene.get_node_or_null("PRRRAnimation/BasePlate/ArmAssembly/Joint2") as Node2D
	var joint3 := scene.get_node_or_null("PRRRAnimation/BasePlate/ArmAssembly/Joint2/Joint3") as Node2D
	var joint4 := scene.get_node_or_null("PRRRAnimation/BasePlate/ArmAssembly/Joint2/Joint3/Joint4") as Node2D
	if run_button == null or auto_loop == null or side_slider == null or \
			axis_slider == null or offset_slider == null or inline_slider == null or \
			speed_slider == null or phase_label == null or joint2 == null or \
			joint3 == null or joint4 == null:
		_fail("required controller nodes are missing")
		return

	side_slider.value = 0
	axis_slider.value = 500
	offset_slider.value = -160
	inline_slider.value = 145
	speed_slider.value = 500
	await process_frame

	var completed_cycles := 0
	for mode in [MODE_LEGACY, MODE_OPTIMIZED]:
		scene.set("InlinePlanner", mode)
		# Export属性本身不触发重建；轻微改变再恢复offset，模拟Idle期间的UI重建。
		offset_slider.value = -159
		await process_frame
		offset_slider.value = -160
		await process_frame

		for cycle in range(10):
			var expected_next_button := "Run place" if run_button.text == "Run pick" else "Run pick"
			var home := Vector3(joint2.rotation, joint3.rotation, joint4.rotation)
			run_button.emit_signal("pressed")
			var saw_motion := false
			var frames := 0
			var previous := home
			while frames < 1200:
				await process_frame
				frames += 1
				var current := Vector3(joint2.rotation, joint3.rotation, joint4.rotation)
				if not is_finite(current.x) or not is_finite(current.y) or not is_finite(current.z):
					_fail("non-finite joint angle, mode=%s cycle=%s" % [mode, cycle])
					return
				var maximum_frame_step: float = max(
					abs(current.x - previous.x),
					max(abs(current.y - previous.y), abs(current.z - previous.z)))
				if maximum_frame_step > deg_to_rad(90.0):
					_fail(
						"joint flash >90deg/frame, mode=%s cycle=%s step=%sdeg" %
						[mode, cycle, rad_to_deg(maximum_frame_step)])
					return
				previous = current

				if phase_label.text.find("Idle") == -1:
					saw_motion = true
				elif saw_motion:
					break

			if not saw_motion or phase_label.text.find("Idle") == -1:
				_fail("cycle timeout, mode=%s cycle=%s phase=%s" % [mode, cycle, phase_label.text])
				return
			if run_button.text != expected_next_button:
				_fail(
					"pick/place ownership did not toggle, mode=%s cycle=%s button=%s" %
					[mode, cycle, run_button.text])
				return
			var returned_home := Vector3(joint2.rotation, joint3.rotation, joint4.rotation)
			if (returned_home - home).length() > 0.01:
				_fail(
					"retract did not return to the same home pose, mode=%s cycle=%s delta=%s" %
					[mode, cycle, (returned_home - home).length()])
				return
			completed_cycles += 1

	# Auto Loop覆盖：在优化模式下观察至少3个完整往返，再主动关闭。
	scene.set("InlinePlanner", MODE_OPTIMIZED)
	offset_slider.value = -159
	await process_frame
	offset_slider.value = -160
	await process_frame
	auto_loop.button_pressed = true
	var auto_cycles := 0
	var was_idle := true
	var auto_frames := 0
	while auto_cycles < 3 and auto_frames < 3600:
		await process_frame
		auto_frames += 1
		var is_idle := phase_label.text.find("Idle") != -1
		if is_idle and not was_idle:
			auto_cycles += 1
		was_idle = is_idle
	auto_loop.button_pressed = false
	if auto_cycles < 3:
		_fail("auto loop did not complete 3 cycles")
		return

	print((
		"[InlinePlannerRuntimeValidation] COMPLETE manual_cycles=%s auto_cycles=%s " +
		"modes=Legacy,Optimized pick_place=pass reverse_home=pass") %
		[completed_cycles, auto_cycles])
	quit(0)

func _fail(message: String) -> void:
	push_error("[InlinePlannerRuntimeValidation] FAIL: %s" % message)
	quit(1)
