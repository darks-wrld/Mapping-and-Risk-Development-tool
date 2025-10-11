# PlayerController.gd v1.0
# Changelog: Initial script for player movement, jump, and wall interactions.
extends CharacterBody2D

@export var move_speed: float = 300.0
@export var jump_velocity: float = -400.0
@export var wall_jump_velocity_x: float = 350.0
@export var wall_jump_velocity_y: float = -350.0
@export var wall_slide_gravity: float = 100.0

# Get the gravity from the project settings to be synced with RigidBody nodes.
var gravity = ProjectSettings.get_setting("physics/2d/default_gravity")

@onready var animated_sprite = $AnimatedSprite2D
@onready var wall_checker = $WallChecker

func _physics_process(delta):
	# Add the gravity.
	if not is_on_floor():
		velocity.y += gravity * delta

	# Handle Wall Sliding and Wall Jumping
	if wall_checker.is_colliding() and not is_on_floor():
		handle_wall_interaction()
	else:
		# Handle regular movement and jumping
		handle_movement()
		handle_jump()

	move_and_slide()

func handle_movement():
	# Get the input direction and handle the movement/deceleration.
	var direction = Input.get_axis("ui_left", "ui_right")
	if direction:
		velocity.x = direction * move_speed
	else:
		velocity.x = move_toward(velocity.x, 0, move_speed)

func handle_jump():
	if Input.is_action_just_pressed("ui_accept") and is_on_floor():
		velocity.y = jump_velocity
		# AudioManager.play_sound("PLAYER_JUMP")

func handle_wall_interaction():
	# Slow down fall speed for wall slide
	if velocity.y > 0:
		velocity.y = min(velocity.y, wall_slide_gravity)

	# Wall Jump
	if Input.is_action_just_pressed("ui_accept"):
		var wall_normal = wall_checker.get_collider().get_normal()
		velocity.x = wall_normal.x * wall_jump_velocity_x
		velocity.y = wall_jump_velocity_y
		# AudioManager.play_sound("PLAYER_JUMP")

func die():
	# Called by GameManager or traps
	print("Player has died.")
	# Play death burst animation
	# GameManager.restart_level()
	queue_free() # Or hide and reset position