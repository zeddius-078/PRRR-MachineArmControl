extends Node

const SHOWCASE_SCENE := preload("res://PRRR_Arm/DemoShowcase/demo_showcase.tscn")


func _ready() -> void:
	var showcase := SHOWCASE_SCENE.instantiate()
	add_child(showcase)
	await get_tree().process_frame
	await get_tree().process_frame

	if not _active_demo_is(showcase, "TransferMaskDemo"):
		get_tree().quit(1)
		return

	var single_arm_button := showcase.get_node(
		"Navigation/Toolbar/Content/SingleArmButton") as Button
	single_arm_button.emit_signal("pressed")
	await get_tree().process_frame
	if not _active_demo_is(showcase, "ProceduralTransferDemo"):
		get_tree().quit(1)
		return

	var station_transfer_button := showcase.get_node(
		"Navigation/Toolbar/Content/StationTransferButton") as Button
	station_transfer_button.emit_signal("pressed")
	await get_tree().process_frame
	if not _active_demo_is(showcase, "TransferMaskDemo"):
		get_tree().quit(1)
		return

	print("[DemoShowcaseSmoke] PASS: station -> single arm -> station")
	get_tree().quit(0)


func _active_demo_is(showcase: Node, expected_name: String) -> bool:
	var host := showcase.get_node("DemoHost")
	if host.get_child_count() != 1:
		push_error("DemoHost must contain exactly one demo")
		return false
	if host.get_child(0).name != expected_name:
		push_error("Unexpected active demo: " + str(host.get_child(0).name))
		return false
	return true
