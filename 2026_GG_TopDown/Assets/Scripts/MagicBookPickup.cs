using UnityEngine;

public class MagicBookPickup : MonoBehaviour
{
    public TopDownPlayer player;
    public GameObject prompt;              // 없으면 비워두어도 됨
    public bool destroyOnPickup = true;    // true면 책 오브젝트 삭제, false면 비활성화

    private bool isCollected = false;

    void Reset()
    {
        Talk talk = GetComponent<Talk>();
        if (talk != null)
        {
            if (prompt == null) prompt = talk.prompt;
            if (player == null && talk.dialogueBox != null)
            {
                player = FindFirstObjectByType<TopDownPlayer>();
            }
        }
    }

    // 대화 선택지(onChoice1 / onChoice2)나 대화 종료 후 호출하기 좋은 메서드
    public void CollectBook()
    {
        if (isCollected) return;
        isCollected = true;

        if (player == null)
        {
            player = FindFirstObjectByType<TopDownPlayer>();
        }

        if (player != null)
        {
            player.UnlockMagic();
        }

        if (prompt != null)
        {
            prompt.SetActive(false);
        }

        if (destroyOnPickup)
        {
            Destroy(gameObject);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}