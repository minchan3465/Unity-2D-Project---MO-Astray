using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EyeController : MonoBehaviour
{
	private Transform parentTransform;

	[SerializeField] private GameObject arrow;
	private ArrowController arrowController;

	private Vector3 collision_normal_Vector;

	private void Awake() {
		arrow.TryGetComponent(out arrowController);
		transform.parent.TryGetComponent(out parentTransform);
		vector_set(new Vector3(0f, -0.08f));	//기본 eye_shake 값. (변하지 않음...!)
	}

	private void Update() {
		if (Input.GetMouseButton(0) || Input.GetMouseButton(1)) {
			position_set();
			if (arrowController.get_mouse_distance_Vector.magnitude > 1f) {
				//만약 범위가 넘어가졌다면, 눈 제한 (화살표랑 같은 시스템!!)
				position_set();
			}
		}
	}

	private void position_set() {
		//(플레이어 캐릭터 위치 기준 + 포지션 조정값) + 마우스 단위벡터 * 벡터크기 값
		transform.position = (parentTransform.position + collision_normal_Vector) 
								+ arrowController.get_mouse_distance_Vector * 0.02f;
	}

	//mo_eye = -0.04f
	//mo_eye_shake = -0.08f
	//corner = 0.03f,0.03f

	public void vector_set(Vector3 vector) {
		transform.position = parentTransform.position + vector;
		collision_normal_Vector = vector;
	}
}
