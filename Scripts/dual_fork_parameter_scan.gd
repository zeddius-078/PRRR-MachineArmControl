extends SceneTree

func _init() -> void:
	call_deferred("_run")

func _run() -> void:
	var packed := load("res://PRRR_Arm/DualForkTransfer_demo/dual_fork_transfer_demo.tscn")
	if packed == null:
		push_error("DualFork scan could not load scene.")
		quit(1)
		return

	var scene: Node = packed.instantiate()
	root.add_child(scene)
	await process_frame

	var sides := [0, 1, 2, 3]
	var offsets := [-220.0, 0.0, 220.0]
	var pitches := [80.0, 112.0, 160.0]
	var clearances := [100.0, 140.0, 200.0]
	var failures := 0
	var total := 0

	for side in sides:
		for offset in offsets:
			for pitch in pitches:
				for clearance in clearances:
					total += 1
					var ok: bool = scene.call("ConfigureForParameterScan", side, offset, pitch, clearance)
					if not ok:
						failures += 1
						push_error("DualFork parameter scan failed: side=%s offset=%s pitch=%s clearance=%s" % [side, offset, pitch, clearance])
					await process_frame

	if failures > 0:
		push_error("DualFork parameter scan failures=%d total=%d" % [failures, total])
		quit(1)
		return

	print("DualForkParameterScanComplete total=", total)
	quit(0)
