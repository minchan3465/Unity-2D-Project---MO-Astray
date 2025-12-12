using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerColliderCalculator : MonoBehaviour {
	public enum position_type {
		air,
		platform_up,
		platform_right,
		platform_down,
		platform_left,

		platform_leftup,
		platform_rightup,
		platform_leftdown,
		platform_rightdown
	}

	[SerializeField] private bool acting = false;
	public bool get_isActing => acting;

	[SerializeField] private position_type position;
	public position_type get_position => position;

	private float playerRadius = 0.135f;

	private Transform cur_collision_transform;

	private PlayerController PC;

	//모서리를 위한 외부 충돌 감지 empty 오브젝트
	//PC = PlayerCollsion
	[SerializeField] private GameObject PC_left_down;
	[SerializeField] private GameObject PC_down;
	[SerializeField] private GameObject PC_right_down;

	//PCC PlayerCollision
	private PlayerCollisionCheck PCC_left_down;
	private PlayerCollisionCheck PCC_down;
	private PlayerCollisionCheck PCC_right_down;

	private void Awake() {
		transform.TryGetComponent(out PC);
		PC_left_down.TryGetComponent(out PCC_left_down);
		PC_down.TryGetComponent(out PCC_down);
		PC_right_down.TryGetComponent(out PCC_right_down);
	}

	private void Update() {
		//모서리 판정 실시간 계산!!
		//일단 평범하게 돌아다닐때와 벽에 붙었을 때...
		if (acting) { return; }

		switch (position) {
			case position_type.platform_up:
				if (PCC_down.on) {
					if (!PCC_left_down.on && Input.GetKey(KeyCode.A)) { position = position_type.platform_leftup; Move_wall_to_corner(-1f, 1f);}
					else if (!PCC_right_down.on && Input.GetKey(KeyCode.D)) { position = position_type.platform_rightup; Move_wall_to_corner(1f, 1f); }
				}
				break;
			case position_type.platform_right:
				if (PCC_down.on) {
					if (!PCC_left_down.on && Input.GetKey(KeyCode.W)) { position = position_type.platform_rightup; Move_wall_to_corner(1f, 1f); }
					else if (!PCC_right_down.on && (PC.get_isSliding || Input.GetKey(KeyCode.S))) { position = position_type.platform_rightdown; Move_wall_to_corner(1f, -1f); }
				}
				break;
			case position_type.platform_left:
				if (PCC_down.on) {
					if (!PCC_left_down.on && (PC.get_isSliding || Input.GetKey(KeyCode.S))) { position = position_type.platform_leftdown; Move_wall_to_corner(-1f, -1f); }
					else if (!PCC_right_down.on && Input.GetKey(KeyCode.W)) { position = position_type.platform_leftup; Move_wall_to_corner(-1f, 1f); }
				}
				break;
			case position_type.platform_down:
				if (PCC_down.on) {
					if (!PCC_left_down.on && Input.GetKey(KeyCode.D)) { position = position_type.platform_rightdown; Move_wall_to_corner(1f, -1f); }
					else if (!PCC_right_down.on && Input.GetKey(KeyCode.A)) { position = position_type.platform_leftdown; Move_wall_to_corner(-1f, -1f); }
				}
				break;
			case position_type.platform_leftup:
				if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.S)) { position = position_type.platform_left; Move_corner_to_wall(-1f, -1f, 0f, -0.045f); }
				if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.W)) { position = position_type.platform_up; Move_corner_to_wall(1f, 1f, 0.045f, 0f); }
				break;
			case position_type.platform_rightup:
				if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.S)) { position = position_type.platform_right; Move_corner_to_wall(1f, -1f, 0f, -0.045f); }
				if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.W)) { position = position_type.platform_up; Move_corner_to_wall(-1f, 1f, -0.045f, 0f); }
				break;
			case position_type.platform_leftdown:
				if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.W)) { position = position_type.platform_left; Move_corner_to_wall(-1f, 1f, 0f, 0.045f); }
				if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.S)) { position = position_type.platform_down; Move_corner_to_wall(1f, -1f, 0.045f, 0f); }
				break;
			case position_type.platform_rightdown:
				if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.W)) { position = position_type.platform_right; Move_corner_to_wall(1f, 1f, 0f, 0.045f); }
				if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.S)) { position = position_type.platform_down; Move_corner_to_wall(-1f, -1f, -0.045f, 0f); }
				break;
		}
	}

	private void OnCollisionEnter2D(Collision2D collision) {
		//부딫힌 플랫폼의 상하좌우를 구분한다. ~> 법선벡터 사용!!
		if (collision.transform.CompareTag("Platform") || collision.transform.CompareTag("Box")) {
			cur_collision_transform = collision.transform;
			Vector2 collision_face = collision.GetContact(0).normal;
			if (collision_face.x > 0) { position = position_type.platform_right; }//오른쪽
			if (collision_face.x < 0) { position = position_type.platform_left; } //왼쪽
			if (collision_face.y > 0) { position = position_type.platform_up; }   //위
			if (collision_face.y < 0) { position = position_type.platform_down; } //아래

			//Debug.Log(collision.transform.name);
			//Debug.Log(collision_face);
			//Debug.Log(position);

			//collision.transform.position = CTP;
			//collision.transform.localScale = CTS;
			Vector3 CTP = collision.transform.position;
			Vector3 CTS = collision.transform.localScale;
			collision.transform.TryGetComponent(out BoxCollider2D cBC2D);

			if (transform.position.x < (CTP.x + CTS.x)
				&& transform.position.x > (CTP.x - CTS.x)
				&& transform.position.y < (CTP.y + CTS.y)
				&& transform.position.y > (CTP.y - CTS.y)) {
				if(position == position_type.platform_up || position == position_type.platform_down) {
					transform.position = new Vector3(
						transform.position.x, 
						CTP.y + (collision_face.y * ((CTS.y * cBC2D.size.y) * 0.5f + playerRadius)), 
						transform.position.z);
				} else {
					transform.position = new Vector3(
						CTP.x + (collision_face.x * ((CTS.x * cBC2D.size.x) * 0.5f + playerRadius)), 
						transform.position.y, 
						transform.position.z);
				}
			}
		}
	}
	private void OnCollisionExit2D(Collision2D collision) {
		if (collision.transform.CompareTag("Platform") || collision.transform.CompareTag("Box")) {
			position = position_type.air;
		}
	}

	private void Move_corner_to_wall(float x, float y, float x_plus, float y_plus) {
		cur_collision_transform.TryGetComponent(out BoxCollider2D cBC2D);
		transform.position += new Vector3(playerRadius * x * cBC2D.size.x + x_plus, playerRadius * y * cBC2D.size.y + y_plus, 0f);
		acting = true;
		StartCoroutine("acting_end");
	}
	private void Move_wall_to_corner(float x, float y) {
		cur_collision_transform.TryGetComponent(out BoxCollider2D cBC2D);
		transform.position = new Vector3(
			cur_collision_transform.position.x + (cur_collision_transform.localScale.x * 0.5f * x * cBC2D.size.x),
			cur_collision_transform.position.y + (cur_collision_transform.localScale.y * 0.5f * y * cBC2D.size.y),
			0f
			);
		acting = true;
		StartCoroutine("acting_end");
	}

	private IEnumerator acting_end() {
		yield return new WaitForSeconds(0.3f);
		acting = false;
	}
}