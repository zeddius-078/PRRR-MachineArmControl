extends SceneTree

func _init() -> void:
	call_deferred("_run")

func _run() -> void:
	Engine.time_scale = 16.0
	var packed := load("res://PRRR_Arm/Procedural_transfer_Demo/procedural_transfer_demo.tscn")
	if packed == null:
		push_error("Procedural smoke could not load scene.")
		quit(1)
		return

	var scene: Node = packed.instantiate()
	root.add_child(scene)
	await process_frame

	var run_button: Button = scene.get_node_or_null("CanvasLayer/ControlPanel/RunButton") as Button
	var preset_button: Button = scene.get_node_or_null("CanvasLayer/ControlPanel/PresetButton") as Button
	var speed_slider: HSlider = scene.get_node_or_null("CanvasLayer/ControlPanel/MotionSpeedSlider") as HSlider
	var phase_label: Label = scene.get_node_or_null("CanvasLayer/ControlPanel/PhaseLabel") as Label
	var joint2: Node2D = scene.get_node_or_null("PRRRAnimation/BasePlate/ArmAssembly/Joint2") as Node2D
	var joint3: Node2D = scene.get_node_or_null("PRRRAnimation/BasePlate/ArmAssembly/Joint2/Joint3") as Node2D
	var joint4: Node2D = scene.get_node_or_null("PRRRAnimation/BasePlate/ArmAssembly/Joint2/Joint3/Joint4") as Node2D
	if run_button == null or preset_button == null or speed_slider == null or phase_label == null:
		push_error("Procedural smoke could not find UI nodes.")
		quit(1)
		return
	if joint2 == null or joint3 == null or joint4 == null:
		push_error("Procedural smoke could not find robot joints.")
		quit(1)
		return

	var total_frames := 0
	var completed_cycles := 0
	for speed in [100.0, 500.0, 1200.0]:
		speed_slider.value = speed
		await process_frame
		for preset_index in range(5):
			run_button.emit_signal("pressed")
			var cycle_frames := 0
			var saw_motion := false
			while cycle_frames < 1200:
				await process_frame
				cycle_frames += 1
				total_frames += 1
				if not is_finite(joint2.rotation) or not is_finite(joint3.rotation) or not is_finite(joint4.rotation):
					push_error("Procedural smoke found a non-finite joint angle.")
					quit(1)
					return
				if phase_label.text.find("Idle") == -1:
					saw_motion = true
				elif saw_motion:
					completed_cycles += 1
					break

			if not saw_motion or phase_label.text.find("Idle") == -1:
				push_error(
					"Procedural smoke timed out. speed=%s preset=%s phase=%s" %
					[speed, preset_index, phase_label.text]
				)
				quit(1)
				return

			preset_button.emit_signal("pressed")
			await process_frame

	print(
		"ProceduralSmokeComplete cycles=%s frames=%s speeds=100,500,1200 presets=5" %
		[completed_cycles, total_frames]
	)
	quit(0)
