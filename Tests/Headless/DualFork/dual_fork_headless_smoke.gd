extends SceneTree

func _init() -> void:
	call_deferred("_run")

func _run() -> void:
	Engine.time_scale = 16.0
	var packed := load("res://PRRR_Arm/DualForkTransfer_demo/dual_fork_transfer_demo.tscn")
	if packed == null:
		push_error("DualFork smoke could not load scene.")
		quit(1)
		return

	var scene: Node = packed.instantiate()
	root.add_child(scene)
	await process_frame

	var run_button: Button = scene.get_node_or_null("CanvasLayer/ControlPanel/RunButton") as Button
	if run_button == null:
		push_error("DualFork smoke could not find RunButton.")
		quit(1)
		return

	run_button.emit_signal("pressed")

	var frames := 0
	var finished := false
	while frames < 1800:
		await process_frame
		frames += 1
		if frames > 10 and run_button.text == "Run swap":
			finished = true
			break

	if not finished:
		push_error("DualFork smoke timed out.")
		quit(1)
		return

	print("DualForkSmokeComplete frames=", frames)
	quit(0)
