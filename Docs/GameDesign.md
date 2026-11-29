# ゲーム企画・仕様書

この文書はChatGPTでの企画相談とCodexでの実装作業の共通参照先。企画上の意図と現行の試作を区別し、実装されているだけで正式採用とは判断しない。調整値の正本は各シーン、Prefab、設定アセットのInspectorに置き、この文書から参照する。

- **企画**：目指す体験・ルール。実装済みとは限らない。
- **現状**：リポジトリ内のシーン・コードから確認できる試作の状態。正式採用を意味しない。
- **暫定**：企画として仮置きした内容。
- **要確認**：採用・仕様・試遊結果をまだ判断できない内容。

## ゲームの概要

**企画**：ステージ制の群像劇。主人公は回によって変わり、同じ人物が再登場することもある。駅・モール・会社ビルなどの日常的な場所に加え、王城・魔王城などの非日常的な場所も舞台にする。最初の試作は新潟駅をモチーフにした架空の駅。

プレイヤーはトイレの場所を初めから知らず、案内板などの視覚情報を頼りに探す。人の流れを見て空いた隙間に走り込みながら、便意ゲージがMAXになる前に使用可能な個室の大便器の正面に到達するとクリア。MAXで失敗となる。

**現状**：駅の仮マップと移動操作がある。主人公の切り替え、ストーリーは未実装。試遊用の便意ゲージと100到達時の失敗判定がある。使用可能な個室の大便器の正面に到達すると一度だけクリアし、仮の画面表示を出す。

## 駅ステージと探索

**企画**：改札前から始まり、人の流れが交差するコンコースを抜けると、階段の下に清掃中のトイレがある。そこから引き返すルートと連絡通路を回るルートで、使える個室がある別のトイレに行ける。案内板は分かれ道に着く手前から見えるように配置する。満室や清掃中は現地で分かる。

**現状**：`Assets/Scenes/StationPrototype.unity` に改札、交差する通行人、階段下の清掃中トイレ、2つの迂回経路、開いた個室と案内板を配置している。利用可能なトイレは奥の通路を20ユニット延長した先に配置した試作で、距離感は試遊後に要確認。清掃中・利用可能は固定の見た目で表現している。案内板は英語の仮表示。開いた個室はモデル上の空間であり、状態を持つトイレ機能ではない。`Assets/Editor/StationRouteCheck.cs` は2経路の衝突チェックを行うが、試遊での視認性や誘導の検証には代わらない。

**要確認**：現在の案内板が実際の画角・移動速度で分岐前に読めるか、両ルートの分かりやすさ、個室への進入・到達が遊びとして成立するか。駅全体のレイアウトや表現の正式採用も未確認。

## 会社ステージの試作

**現状**：`Assets/Scenes/CompanyPrototype.unity` は10階建ての仮マップ。7階の自席前から開始し、1階はガラス入口・受付・待合、2〜10階は共通の執務室とエレベーターホールを持ち、7階を基に2〜6階と8〜10階の壁・床・家具・エレベーターホールを更新した。1階は従来のエントランスを維持している。4〜10階にトイレを設け、7階の配置を基に各階に小便器3台と閉じた個室3つを仮配置している。7階にはカードキーの配置候補とカードリーダーの仮モデルがあるが、取得・開錠は未実装。

**移動の試作**：2〜10階には7階で調整された形の階段を配置し、各階の階段周辺に踊り場と通路を揃えた試作。エレベーターは近くでEを押し、1〜9キーまたは0キー（10階）で移動する。7階を基にした2〜10階のホールには4つのエレベーターPrefabがある。1階との接続、回転したエレベーターの乗降位置、階段での移動経路は手動試遊で再確認が必要。各階は `Company Building` 以下の `Floor 01`〜`Floor 10` にまとめ、床・壁の部材と机は `Assets/CompanyPrototype/Prefabs` の共通Prefabを使用する。便意ゲージは経路試用のため増加量0で、難度調整は未着手。社員による個室争奪は未実装。

**要確認**：階段の見た目、フロアの誘導・広さ、エレベーターの操作感、個室・カードキーのゲーム仕様は手動試遊後に調整する。

## カメラと操作

**採用仕様（暫定）**：現在の背後寄りのTPS視点と、シーンに保存されたInspector調整を現時点の本仕様として採用する。今後の調整はあり得る。`Assets/Scenes/StationPrototype.unity` の `Main Camera` / `Station Follow Camera` を設定値の正本とする。

**当初の企画意図**：斜め上からの俯瞰寄りの三人称視点。プレイヤーを画面中央より少し下に置き、進行方向のトイレ案内板と背後から追い越してくる通行人を同時に見られる画角を目指した。プレイヤー周囲の床と通行人の足元が見える広さを想定している。

**現状**：`Assets/Scenes/StationPrototype.unity` の `Main Camera` に `Station Follow Camera` を設定した、背後寄りのTPS視点。Inspectorに保存された現在値は Height 3、Distance 2、Angle 29、Field Of View 70。`Assets/Scripts/StationFollowCamera.cs` が追従、マウスによる水平・上下回転、障害物との距離調整を担当する。高さ・距離・初期角度・視野角と上下の回転範囲はInspectorで変更できる。上下の回転範囲の初期値は-25〜70度で、実際の見え方は試遊で要確認。シーンの値が実際のインスタンス設定であり、スクリプト内の初期値とは異なる。障害物が近い場合、カメラはさらに接近し得る。

`Player` の `Station Walker` はWASDでカメラ基準の水平移動を行い、マウスでカメラを回す。移動中に左Shiftを押すとダッシュし、離すと歩きに戻る。移動入力を離すと慣性なく止まる。Escでカーソルを解放し、クリックで再取得する。`Assets/Scripts/StationWalker.cs` とシーン内 `Player` のInspectorを参照。

**未検証**：採用した現在の画角で案内板・背後の通行人・足元が同時に見えるか。現在の通行人は背後から追い越してくる動きを持たないため、その条件も未検証。

## 便意ゲージ・移動・音

**企画**：

- 移動中は移動距離に応じてゲージが増え、静止中も時間に応じて少しずつ増える。平地で同じ距離を移動すれば歩きとダッシュの増加量は同じ。
- 衝突時の増加量はダッシュのほうが大きい。階段では上りより下りのほうが増えやすい。
- ダッシュに時間制限はない。便意が高まると徐々に遅くなり、限界寸前では走れなくなる。
- 「便意の波」が来ると突然ダッシュできなくなり、歩きも一時的に大幅に遅くなる。波が引くと、その時点のゲージに応じた速度に戻る。
- MAXに近づくほどBGMを小さくする。

**現状**：試遊用ゲージは0〜100で、移動中は衝突後の水平実移動距離、静止中は経過時間に応じて増える。入力だけで進めない場合と視点回転のみの場合は静止扱い。100で失敗し、クリアと同じ更新で100に達した場合は失敗を優先する。クリア・失敗後は増加を止める。再生開始時に開始値に初期化する。ダッシュは持続時間制限なしで、便意の減速開始値から不可値まで速度が直線的に歩行速度へ近づき、不可値以上では歩行になる。ゲージが下がって不可値を下回れば再びダッシュできる。指定した階段を実際に上る・下ると移動距離分にそれぞれの倍率を掛ける。通常の床や踊り場、階段での静止加算および衝突加算には階段倍率を掛けない。高所から落下すると着地時に実際の落下高1mにつき5加算する（試作用の仮値）。通常の小さな段差を除くため、落下高が Character Controller の Step Offset と Skin Width の合計を超えた場合に、落下高に倍率を掛けた値を一度だけ加算する。指定した対象への衝突時には通常・ダッシュ別の値を1回加算し、離れて再接触すると再加算する。複数Colliderを持つ同一対象は1つとして扱う。便意の波はゲージ値に関係なく発生し、発生中はダッシュ不可・歩行速度低下となる。波そのものによるゲージ加算はない。クリア・失敗で波とタイマーを止める。駅BGMはシーン開始時にループ再生し、便意ゲージに応じて音量とローパスフィルターのカットオフを徐々に下げる。ゲージが下がると戻る。心拍音はゲージに応じて徐々に大きくなり、便意の波が始まるたびに腹部の効果音を1回再生する。クリア・失敗時には両効果音を止める。クリア・失敗後はRキーで駅シーンを再読み込みし、所持枠と固定配置を初期化する試遊用リトライがある。駅の階段は仮の形状として配置されている。

**試作用の仮値**：`Assets/Scenes/StationPrototype.unity` の `Player` / `Station Urgency Gauge` に現在のInspector値として開始値10、1mあたり0.35、静止1秒あたり0.08を設定。調整値は試作用で、正式採用は未確認。清掃中のトイレを確認して利用可能な個室に到着した際に80前後になるかは、実際の経路と操作で試遊確認・調整が必要。

**便意の波の試作用仮値**：`Assets/Scenes/StationPrototype.unity` の `Player` / `Station Urgency Wave` は最初および各波の終了後から次の発生まで15〜25秒、持続2秒、歩行速度倍率0.3。試遊後の調整・採用判断は未完了。

**階段の試作用仮値**：`Assets/Scenes/StationPrototype.unity` の `Stairs`、`Stairs (1)`、`Stairs (2)` の `Station Staircase` は上り1.1倍、下り1.3倍。各 `Uphill Direction` はワールド座標で階段の下から上へ向く水平ベクトル。試遊後の調整・採用判断は未完了。

**ダッシュの試作用仮値**：`Assets/Scenes/StationPrototype.unity` の `Player` / `Station Walker` は歩行速度4、基本ダッシュ速度7、減速開始値60、ダッシュ不可値80。操作感と値は試遊後に要確認。

**要確認**：増加率、衝突・階段の算定方法、波の発生条件・長さ、走れなくなる境界、BGMの音量曲線などの具体値。試遊と採用判断の後、設定元をここから参照する。

## 人の流れ・リトライ

**企画**：人やオブジェクトには固定の動きとランダムな動きがある。駅の通行人には歩く速さの個人差を設け、リトライ時に通れる隙や出会う位置が変わり得る。背後から追い越す通行人も想定する。再開地点はステージ開始とチェックポイントが候補。

**現状**：シーンの `Crossing passenger` は5人。`Assets/Scripts/CrowdWalker.cs` により固定された両端間を往復し、開始時の移動位相のみランダム。シーン上の各 `CrowdWalker` の speed はすべて1.4で、速度の個人差や追い越し動作はない。通行人には固体Colliderと Station Collision Target を設定し、プレイヤーにぶつかると止まる。通行人が静止中のプレイヤーに接触した場合も通常時の衝突加算を行う。試遊用リトライは駅シーンの再読み込み。チェックポイントは未実装。

**衝突の試作用仮値**：各 `Crossing passenger` の `Station Collision Target` は Walking Increase 2、Dashing Increase 5。指定のない壁・床・階段は衝突分を加算しない。値や群衆の通行感は試遊後に要確認。

**要確認**：再開地点の採用方法、通行人の経路・速度・ランダム性、衝突や回避の具体的なルール。

## トイレと個室

**企画**：満室や清掃中で使えないことは現地で分かる。個室がプレイ中ずっと埋まっているか、時間で空くかはステージごとに変える。個室内の人がスマホを見ているなど、何をしているか分かる演出を入れたい。

**採用仕様**：トイレの基本形状は現在の駅シーンの配置を基準とする。再利用用の `Assets/Prehab/RestroomFixtures/Prefabs/Station Restroom.prefab` に入口・壁・床・個室・小便器・手洗い場をまとめた。

**現状**：2階の `Station Restroom` はトイレ内に待機する18人の行列があり、入口の外からは壁の奥に隠れる。個室前の通行を塞ぎ、2階の全個室のクリア判定を無効にしている。行列は固定配置の試作で、表示・導線は手動試遊で要確認。1階には清掃中の表示と固定された開いた個室がある。駅シーンの各個室の大便器の正面にプレイヤー専用のクリアTriggerを配置している。1階は開いた個室のみ有効で、閉じた2室と2階の全個室はTriggerの Is Available をオフにしている。ゴールの抽選・個室状態管理は未実装。ゲージが100未満の場合に限りクリアできる。満室や経時的な空き、個室内の人物・行動の演出は未実装。

**要確認**：各ステージの個室状態、空くタイミングや演出の見せ方。

## アイテム

**企画**：アイテムは1個まで持て、任意のタイミングで使用できる。出現候補地点は固定し、アイテムの種類と「何もなし」を抽選する。長いステージでは必要に応じてお守りを確定配置する。お守りは便意ゲージを下げる。

**企画**：トイレレーダーは1回使い切り。試作では使用時に直線距離が最も近いトイレ入口1か所を選び、指定時間アイコンで示す。満室・清掃中の確認情報による候補除外は状態管理の実装後に検討する。

**現状**：駅シーンに試遊用のお守り1個を固定配置。所持枠は1個で、プレイ中に近づいて左クリックで拾い、右クリックで使用して便意ゲージを25減らす（下限0）。枠が埋まっている場合は拾えず床に残る。カーソル解放中はクリックによる再ロックが優先され、そのクリックでは拾わない。クリア・失敗後は使用と取得を無効にし、Rキーでシーンを再読み込みすると所持枠と配置が初期状態に戻る。同じ枠でトイレレーダーも拾って使える。使用成功時に最寄りの入口にアイコンを10秒表示し、表示中は移動・カメラ操作が可能。候補がない場合は消費しない。抽選と確認済みの状態管理は未実装。

**要確認**：入口の見え方、状態管理による候補除外、抽選確率やお守りの効果量。

## 実装・設定の参照先

- 会社ステージ：`Assets/Scenes/CompanyPrototype.unity`。各階は `Company Building` 以下にあり、7階の一部の家具・階段・エレベーターはシーン直下。共通Prefabは `Assets/CompanyPrototype/Prefabs/Office Elevator.prefab` で、各階の同じ水平位置に置き、`Floor Height` と `Floor One Height` を建物に合わせて設定する。
- 駅の配置と各インスタンスの設定：`Assets/Scenes/StationPrototype.unity`。Build Settingsではこのシーンが有効（`ProjectSettings/EditorBuildSettings.asset`）。
- トイレレーダー：駅シーンの `Player` / `Station Toilet Radar` で表示時間（試用値10秒）、アイコンの近距離サイズ（40）、最小サイズ（20）、距離範囲（5〜50m）、画面端の余白、画像を調整。遠いほどアイコンを小さくする。値と視認性は試遊後に要確認。対象候補は `Station Toilet Entrance` を付けた入口マーカー。別ステージでは各トイレ入口に空のGameObjectを置き、同コンポーネントを追加する（Collider不要）。`Assets/Art/References/toiletIcon.png` を表紙と表示に使用。挙動は `StationToiletRadar.cs`、`StationRadarPickup.cs`、`StationItemSlot.cs`。
- お守り：駅シーンの `Test Omamori` / `Station Omamori` の `Recovery Amount`（試用値25）。拾得距離は `Player` / `Station Item Slot` の `Pickup Distance`（試用値2）。挙動は `Assets/Scripts/StationOmamori.cs` と `Assets/Scripts/StationItemSlot.cs`。
- 駅BGM：`Assets/Audio/BGM/1_stationBGM.mp3`。`Assets/Scenes/StationPrototype.unity` の `Station BGM` / `Audio Source` が自動再生・ループする。`Station Bgm Distance` の試用値はゲージ0で音量0.5・カットオフ22000Hz、100で音量0.1・1400Hz、遷移0.5秒。音量とこもり具合の調整は同コンポーネントを使用する。聴感と採用は試遊後に要確認。挙動は `Assets/Scripts/StationBgmDistance.cs`。
- 心拍音・腹部の効果音：駅シーンの `Station Urgency Sounds` / `Station Urgency Sounds`。試用値は心拍音のゲージ0時0、100時0.6、腹部の音0.7、音量遷移0.5秒。音源は `Assets/Audio/SE/heartbeat.mp3` と `Assets/Audio/SE/stomach.mp3`。聴感・音量は試遊後に要確認。挙動は `Assets/Scripts/StationUrgencySounds.cs`。
- 便意の波の間隔・持続時間・歩行速度倍率：駅シーンの `Player` / `Station Urgency Wave`。挙動は `Assets/Scripts/StationUrgencyWave.cs` と `Assets/Scripts/StationWalker.cs`。
- 落下高1mあたりの加算量：駅シーンの `Player` / `Station Urgency Gauge` の `Increase Per Fall Meter`（仮値5）。挙動は `Assets/Scripts/StationUrgencyGauge.cs`。小段差の判定基準は駅シーンの `Player` / `Character Controller` の Step Offset と Skin Width。
- ゲージの開始値・移動距離あたり・静止時間あたりの増加量：`Assets/Scenes/StationPrototype.unity` の `Player` / `Station Urgency Gauge`。挙動は `Assets/Scripts/StationUrgencyGauge.cs`。
- 階段の向きと上り・下り倍率：上記シーンの各階段 / `Station Staircase`。挙動は `Assets/Scripts/StationStaircase.cs` と `Assets/Scripts/StationUrgencyGauge.cs`。
- クリア判定：`Assets/Scenes/StationPrototype.unity` 内の各個室のクリアTrigger、挙動は `Assets/Scripts/StationClearTrigger.cs`、共通クリア状態は `Assets/Scripts/StationClearState.cs`。
- `Main Camera` の追従設定：上記シーンの `Station Follow Camera`。挙動は `Assets/Scripts/StationFollowCamera.cs`。
- プレイヤーの歩行・ダッシュ速度、減速開始値、ダッシュ不可値、回転速度：上記シーンの `Player` / `Station Walker`。挙動は `Assets/Scripts/StationWalker.cs`。
- 衝突対象ごとの加算量：対象の共通親に付けた `Station Collision Target`。通行人の設定は上記シーンの各 `Crossing passenger`。挙動は `Assets/Scripts/StationCollisionTarget.cs` と `Assets/Scripts/StationWalker.cs`。
- 通行人の両端・速度：上記シーンの各 `Crossing passenger` / `Crowd Walker`。挙動は `Assets/Scripts/CrowdWalker.cs`。
- シーン生成のひな形：`Assets/Editor/StationSceneBuilder.cs` と `Assets/Editor/StationThirdPersonSetup.cs`。生成時にシーンを作り直すため、現在のInspector調整をそのまま保持するとは限らない。
- 2階の行列・進入防止：駅シーンの `Station Restroom` / `Crowded restroom queue`。各個室の利用可否は同インスタンス内の `Station Clear Trigger`。
- トイレ基本形状：`Assets/Prehab/RestroomFixtures/Prefabs/Station Restroom.prefab`。入口マーカー1個と3個室（利用可能1・閉鎖2）の判定を含む。シーン内の元配置とは別アセット。
- 設備・小物のPrefab：`Assets/Prehab/RestroomFixtures/Prefabs` および `Assets/StationProps/Prefabs`。ゲームプレイ用の独立した設定アセット（`.asset`）はない。Project SettingsにはUnityのプロジェクト設定がある。
- 別シーン：`Assets/Scenes/Stage1_Station.unity`。Build Settingsへの登録は未設定。




