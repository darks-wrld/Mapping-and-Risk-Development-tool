# TrapController.gd v1.0
# Changelog: Initial script to handle generic trap and trigger logic.
extends Area2D

# --- This data would be populated from the level's JSON file ---
@export var triggers: Array[Dictionary] = [] # e.g., [{"event": "ON_PLAYER_COLLISION_ENTER", "action": "DISAPPEAR", ...}]

@export var is_hidden: bool = false # Example property

func _ready():
	if is_hidden:
		visible = false
		get_node("CollisionShape2D").disabled = true # Disable collision as well

	# Connect signals for collision detection
	body_entered.connect(_on_body_entered)

func _on_body_entered(body):
	if body.is_in_group("player"):
		process_triggers("ON_PLAYER_COLLISION_ENTER")

# This would be called by a separate proximity checker node
func on_player_proximity():
	process_triggers("ON_PLAYER_PROXIMITY")

func process_triggers(event_type: String):
	for trigger in triggers:
		if trigger.event == event_type:
			# Find the target node if specified, otherwise target self
			var target_node = self
			if trigger.has("target_id") and not trigger.target_id.is_empty():
				target_node = get_tree().get_root().find_child(trigger.target_id, true, false)

			if target_node:
				# Execute the action after a delay
				var delay_sec = trigger.get("delay_ms", 0) / 1000.0
				if delay_sec > 0:
					await get_tree().create_timer(delay_sec).timeout

				target_node.execute_action(trigger.action)

func execute_action(action: String):
	print("Executing action '%s' on %s" % [action, name])

	if action == "DISAPPEAR":
		hide()
		get_node("CollisionShape2D").disabled = true
	elif action == "APPEAR":
		show()
		get_node("CollisionShape2D").disabled = false
		# Optional: Play an alert sound
		# AudioManager.play_sound("SPECIAL_ALERT")
	elif action == "KILL_PLAYER":
		GameManager.player_failed()
	# ... add other actions like REVERSE_GRAVITY, etc.