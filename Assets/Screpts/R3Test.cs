using UnityEngine;
using System;
using R3;
//using System.Diagnostics;

//UniRx(R3) 練習用テスト
public class R3Test : MonoBehaviour
{
    // ReactiveProperty：値が変わった際に通知する変数
    readonly ReactiveProperty<int> _counter = new ReactiveProperty<int>(0);
    
    void Start()
    {
        // 指定した時間ごとに通知を飛ばす発生源
        Observable.Interval(TimeSpan.FromSeconds(1))
            // 通知を受け取った際に実行する予約内容
            .Subscribe(x =>
            {
                _counter.Value++;// ReactivePropertyの中身の書き換え、値のインクリメント
                Debug.Log($"[R3] 1秒経過：合計{_counter.Value}秒");// 書き換えた内容を出力
            })
        .AddTo(this);// オブジェクトを破棄する際に通知も同時に停止

        // 時間ではなく変数自体を通知発信の対象にする。
        _counter
            .Subscribe(val =>// _counter.Valueの値が変わった瞬間に実行される
            {
                Debug.Log($"[R3]値が{val}に変化");// 値を出力：Update関数で毎フレーム変化を確認する必要がなくなる
            })
        .AddTo(this);// 破棄
        
    }

}
