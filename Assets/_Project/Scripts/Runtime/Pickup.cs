using UnityEngine;

namespace RollABall
{
    /// <summary>
    /// 可收集物：持續旋轉。物件需設定 PickUp Tag，Collider 需勾選 Is Trigger；
    /// 碰撞判斷、計分與音效由玩家的 BallController.OnTriggerEnter() 處理。
    /// </summary>
    public class Pickup : MonoBehaviour
    {
        [SerializeField] private Vector3 rotationSpeed = new Vector3(15f, 30f, 45f);

        private void Update()
        {
            transform.Rotate(rotationSpeed * Time.deltaTime);
        }
    }
}
