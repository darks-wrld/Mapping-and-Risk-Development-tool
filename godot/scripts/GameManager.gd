# GameManager.gd v1.0
# Changelog: Initial script for game state management, level loading, and state transitions.
# This script should be set up as an Autoload (Singleton) in Project Settings.
extends Node

var current_level_id = 1
var level_file_path = "res://levels/level_{id}.json"

# --- Add references to other nodes ---
# @onready var ui_manager = get_node("/root/UIManager")
# @onready var audio_manager = get_node("/root/AudioManager")
var player_node: Node2D

func _ready():
	load_level(current_level_id)

func load_level(level_id):
	# --- Clear existing level objects ---
	# (Code to remove nodes from the previous level)

	var path = level_file_path.format({"id": str(level_id).pad_zeros(3)})
	var file = FileAccess.open(path, FileAccess.READ)

	if not file:
		print_error("Level file not found at: " + path)
		return

	var json_data = JSON.parse_string(file.get_as_text())
	file.close()

	if not json_data:
		print_error("Failed to parse JSON for level: " + path)
		return

	# --- Instantiate level objects based on json_data ---
	# for obj_data in json_data.game_objects:
	#	  instantiate_object(obj_data)

	print("Level %d loaded." % level_id)
	# ui_manager.update_level_text(level_id)

func player_failed():
	print("Player failed the level.")
	# audio_manager.play_sound("PLAYER_FAILURE")

	# Wait for sound to play before restarting
	await get_tree().create_timer(0.5).timeout
	restart_level()

func player_succeeded():
	print("Player completed the level!")
	# audio_manager.play_sound("LEVEL_SUCCESS")

	# --- Load next level ---
	# var next_level_id = get_next_level_id_from_data()
	# load_level(next_level_id)

func restart_level():
	print("Restarting level.")
	# Reload the current scene to reset everything
	get_tree().reload_current_scene()

# --- Placeholder for object instantiation logic ---
# func instantiate_object(data):
#	  var scene = load("res://scenes/" + data.type + ".tscn")
#	  var instance = scene.instantiate()
#	  instance.position = Vector2(data.x, data.y)
#	  # ... set other properties ...
#	  add_child(instance)