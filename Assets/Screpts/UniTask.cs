using UnityEngine;
using System;
using Cysharp.Threading.Tasks;

public class UniTaskTest : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("UniTaskを開始します。");
        // タスクの順次呼び出しメソッド
        TestAsync().Forget();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    async UniTask TestAsync()
    {
        Debug.Log("一秒待機");
        await UniTask.Delay(1000);

        Debug.Log("更に二秒待機");
        await UniTask.Delay(TimeSpan.FromSeconds(2));

        Debug.Log("更に60フレーム待機");
        await UniTask.DelayFrame(60);

        Debug.Log("全てのタスクが完了しました。");

        Debug.Log("UniTask処理を終了します。");
    }
}
