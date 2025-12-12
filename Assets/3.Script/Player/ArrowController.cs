using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowController : MonoBehaviour
{
    private Vector3 mouse_targetPos;
    private Vector3 mouse_movePos;
    [SerializeField] private Vector3 mouse_distance_Vector;
    private float mouse_arrow_angle;
    private bool neverCancelled = false;
    private bool ray_detect = true;

    public Vector3 get_mouse_distance_Vector => mouse_distance_Vector;
    public float get_mouse_arrow_angle => mouse_arrow_angle;
    public bool get_neverCancelled => neverCancelled;


    //컴포넌트
    private Transform parentTransform;
    private PlayerController playerController;
    private PlayerColliderCalculator PCC;
    private SpriteRenderer render;

    private void Awake() {
        transform.parent.TryGetComponent(out parentTransform);
        transform.parent.TryGetComponent(out playerController);
        transform.TryGetComponent(out render);
        parentTransform.TryGetComponent(out PCC);
    }

	private void LateUpdate() {
        //LateUpdate로 하는 이유 >> 플레이어 기준 Update에서, 마우스 클릭을 했을 때 Arrow가 활성화 됨.
        //FirstArrow 또한 마우스 클릭했을 경우, 좌표 저장이 됨. 하지만 순서상 비활성화 되어있을때 마우스 클릭 스크립트가 발동이 되어버려서
        //마우스가 지정이 안됨. 이를 해결하기 위해 살짝 늦게 진행.
        if (playerController.get_isRushing) { return; }

        if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1)) { mouseButton_down(); }
        if (Input.GetMouseButton(0) || Input.GetMouseButton(1)) { mouseButton_on(); }

        if ((mouse_distance_Vector.magnitude > 1f || playerController.get_jump_type == PlayerController.JumpType.strong) && playerController.get_JumpCount == 0) {
            //만약 범위가 넘어가졌다면, 화살표 제한 / 또는 1차 점프시 우클릭일 경우
            mouse_distance_Vector = mouse_distance_Vector.normalized;
            transform.position = parentTransform.position + mouse_distance_Vector;
        }

        if (ray_detect && playerController.get_JumpCount == 0) {
            //플레이어 포지션 + 플레이어 콜라이더 범위(거의 근접한 바깥) 기준으로부터 조준방향으로 광선발사
            //중간에 화살표가 아닌 다른 오브젝트 탐지시 점프 캔슬!!
            //두번째 점프는 어짜피 상관없으니 첫번째 점프만...
            RaycastHit2D hit = Physics2D.Raycast(parentTransform.position + (mouse_distance_Vector.normalized *0.14f), mouse_distance_Vector);
            if(hit.collider != null) { 
                if (hit.collider.transform == transform || hit.collider.transform.CompareTag("respawnBox")) { neverCancelled = false; }
                else { neverCancelled = true; }
            }
        }

        if (mouse_distance_Vector.magnitude < 0.15f) {
            render.color = new Color(0f, 0f, 0f, 0f);
            mouse_distance_Vector = Vector3.zero;
        }
        else if ((mouse_distance_Vector.magnitude < 0.25f && playerController.get_JumpCount == 0) || neverCancelled) {
            render.color = Color.red;

        } else {
            render.color = Color.white;
        }
    }

    private void mouseButton_down() {
        neverCancelled = false;
        ray_detect = true;
        //위치 초기화
        transform.position = parentTransform.position;
        //마우스 위치 저장
        mouse_targetPos = Camera.main.ScreenToViewportPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 10f) * 2);        
    }
    private void mouseButton_on() {
        //마우스를 꾹 누르고 있을때...
        mouse_movePos = Camera.main.ScreenToViewportPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 10f) * 2);
        mouse_distance_Vector = mouse_targetPos - mouse_movePos;

        //두 점의 방향 각도 계산
        Debug.Log(Math.Atan2(mouse_distance_Vector.x, mouse_distance_Vector.y));
        mouse_arrow_angle = (float)Math.Atan2(mouse_distance_Vector.x, mouse_distance_Vector.y) * Mathf.Rad2Deg;
        //이 역시 마우스의 벡터 방향의 반대만큼 이동해줘야한다.
        //두번째는 회전만 시켜주면 되므로, 해당 계산을 제외한다.
        if (playerController.get_JumpCount == 0) { transform.position = parentTransform.position + mouse_targetPos - mouse_movePos; } 
        else {
            mouse_distance_Vector = mouse_distance_Vector.normalized;
		}
        //두번째는 최대치인 1f크기 (단위벡터)만큼만 발사 가능.
        
        
        //회전각 (반대 방향으로)
        
        transform.rotation = Quaternion.AngleAxis(mouse_arrow_angle, Vector3.back);
    }

    public void reset_distance_and_angle() {
        mouse_distance_Vector = Vector3.zero;
        mouse_arrow_angle = 0f;
	}


	private void OnTriggerEnter2D(Collider2D collision) {
		if ((collision.transform.CompareTag("Platform") || collision.transform.CompareTag("Box")) && playerController.get_JumpCount == 0) {
            ray_detect = false;
            float check_angle = mouse_arrow_angle + 180f;
            switch (PCC.get_position) {
				case PlayerColliderCalculator.position_type.platform_up:
                    if (check_angle > 92f && check_angle < 268f) { neverCancelled = false; }
                    else { neverCancelled = true; }
                    break;
				case PlayerColliderCalculator.position_type.platform_right:
                    if (check_angle > 182f && check_angle < 358f) { neverCancelled = false; }
                    else { neverCancelled = true; }
                    break;
				case PlayerColliderCalculator.position_type.platform_down:
                    if ((check_angle > 272f && check_angle <= 360f) || (check_angle < 88f && check_angle >= 0f)) { neverCancelled = false; }
                    else { neverCancelled = true; }
                    break;
                case PlayerColliderCalculator.position_type.platform_left:
                    if (check_angle > 2f && check_angle < 178f) { neverCancelled = false; }
                    else { neverCancelled = true; }
                    break;
            }
		}
	}
	private void OnTriggerExit2D(Collider2D collision) {
		if ((collision.transform.CompareTag("Platform") || collision.transform.CompareTag("Box")) && playerController.get_JumpCount == 0) {
            ray_detect = true;
            neverCancelled = false;
        }
	}
}
