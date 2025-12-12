using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerJumpController : MonoBehaviour
{
	private bool jumping = false;
	private ArrowController arrowController;
	private float jump_type_speed = 0f;

	private void Update() {
		if(arrowController != null && jumping) {
			transform.position += arrowController.get_mouse_distance_Vector * jump_type_speed * Time.deltaTime;
		}
	}
	private void OnCollisionEnter(Collision collision) {
		jumping = false;
	}

	public void set_Jump_move(ArrowController arrowController, float jump_type_speed) {
		jumping = true;
		this.arrowController = arrowController;
		this.jump_type_speed = jump_type_speed;
	}
	public void stop_Jump_move() {
		jumping = false;
		jump_type_speed = 0f;
	}
}
