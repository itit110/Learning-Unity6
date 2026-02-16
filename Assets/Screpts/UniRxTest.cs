using UnityEngine;
using UnityEngine.InputSystem;
/*
using UniRx;
using UniRx.Triggers;
using System;

public class UniRxTest : MonoBehaviour
{
    // スペースキー連打防止
    void Start()
    {
        TimeSpan time = TimeSpan.FromSeconds(2);// 通知を２秒ごとに設定
        this.UpdateAsObservable()
            .Where(_ => Keyboard.current.spaceKey.wasPressedThisFrame) // 条件文：Unity6でのキー入力
            .ThrottleFirst(time)// 二秒間は通知しない
            .Subscribe(_ => test())// 時間差で関数呼び出し。コンソールに出力
            .AddTo(this);// オブジェクト破棄時にUniRxも破棄
        
    }

    void test()
    {
        Debug.Log("スペースキーが押されました");
    }
   
}

// 初期化：
// Awake：生成直後一度のみ。GetConponent等に使用
// START：最初のフレーム、初期化、UniRx導入

// 更新
// FixedUpdate：物理演算用途、一定間隔、RigitBody使用
// Update：描画用、毎フレーム（FPSに依存している）。入力検知やタイマーに使用
// LateUpdate：カメラ追従に使用

 破棄
 * OnDestroy：オブジェクトの破棄、メモリ開放、UniRx解除
 */
