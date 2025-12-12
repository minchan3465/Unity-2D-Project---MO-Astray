using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoxController : MonoBehaviour
{
	private PlayerController PC;
	private ArrowController PC_arrowC;
	private Rigidbody2D rigid2D;

	private void Awake() {
		transform.TryGetComponent(out rigid2D);
	}

	private void OnCollisionEnter2D(Collision2D collision) {
		if(collision.transform.CompareTag("Player")) {
			collision.transform.TryGetComponent(out PC);
			PC_arrowC = PC.get_currnetArrowController;

			Debug.Log(PC_arrowC.transform.name);
			Debug.Log(PC.get_jump_type);

			if (PC.get_jump_type == PlayerController.JumpType.strong) {
				rigid2D.bodyType = RigidbodyType2D.Dynamic;
				rigid2D.linearVelocityX = PC_arrowC.get_mouse_distance_Vector.x * 3f;
			} else {
				rigid2D.bodyType = RigidbodyType2D.Kinematic;
				rigid2D.linearVelocity = Vector2.zero;
			}
		}
	}
}
