
using UnityEngine;

public class StoryProgress : MonoBehaviour
{
    public static StoryProgress Instance;

    public bool visitedAdreaHouse = false;

    private void Awake()
    {
        Instance = this;
    }

    // 아드레아의 집 방문 완료
    public void CompleteAdreaHouse()
    {
        visitedAdreaHouse = true;

        Debug.Log("아드레아의 집 방문 완료!");
    }
}
