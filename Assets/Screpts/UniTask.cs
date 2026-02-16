using UnityEngine;
using System;
using UnityEngine.UI;
using Cysharp.Threading.Tasks;
using UnityEngine.InputSystem;
using R3;

// UniTaskとR3練習
public class UniTaskTest : MonoBehaviour
{
    private bool _isClicked;
    [SerializeField] private Image _image;

    void Start()
    {
        // スペースキーが押されたら通知
        Observable.EveryUpdate()
            .Where(_ => Keyboard.current.spaceKey.wasPressedThisFrame)
            .ThrottleFirst(TimeSpan.FromSeconds(2))// 二秒の遅延
            .Subscribe(_ =>
            {
                RedToBlue().Forget();// キー入力で通知があればメソッド呼び出し
            })
            .AddTo(this);

        

        Debug.Log("UniTaskを開始します。");
        CheckClick().Forget();
        // タスクの順次呼び出しメソッド
        //TestAsync().Forget();
    }

    
    // awaitを使用する際は必ずメソッドの宣言の先頭にasyncを付ける
    async UniTask TestAsync()
    {
        // await：非同期処理の待機
        Debug.Log("一秒待機");
        await UniTask.Delay(1000);

        // TaimeSpanを利用して秒単位で表記
        Debug.Log("更に二秒待機");
        await UniTask.Delay(TimeSpan.FromSeconds(2));

        Debug.Log("更に60フレーム待機");
        await UniTask.DelayFrame(60);

        Debug.Log("全てのタスクが完了しました。");

        Debug.Log("UniTask処理を終了します。");

        await RedToBlue();
    }

    async UniTask RedToBlue()
    {
        // Imageオブジェクトの色を赤へ変更
        _image.color = Color.red;
        // ３秒間待機
        Debug.Log("3秒待機");
        await UniTask.Delay(3000);
        // imageオブジェクトの色を青へ変更
        _image.color = Color.blue;
    }

    private async UniTask CheckClick()
    {
        await UniTask.WaitUntil(() => Mouse.current.leftButton.wasPressedThisFrame);
        Debug.Log("クリックを通知");
    }
}
