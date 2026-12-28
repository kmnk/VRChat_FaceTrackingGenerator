# Face Tracking Generator マニュアル

Face Tracking Generator（FTG）は、VRChat のアバターの顔を、自分の顔の動きに合わせて動かす設定を作るツールです。この仕組みを、フェイストラッキング（FT）と呼びます。

FTG は Unity の中で使います。デスクトップの VRChat なら、Web カメラだけで動きます。VR の FT の機器が無くても使えます。

## はじめての FT（顔を動かすまで）

手順を上から順に進めると、VRChat の中で、アバターのまばたきと口が自分の顔に合わせて動くようになります。笑いながら目を閉じたときに、`^ ^` の形で閉じるようにもできます。この形を持っているアバターだけです。

必要なもの:

- VRChat にアップロードしたことのあるアバターの、Unity のプロジェクト（VCC か ALCOM で作ったもの）
- VRChat SDK - Avatars 3.10.6 以上（手順 1 で確認します）
- PC 版の VRChat
- 顔の動きを読む機器。次のどちらか
  - デスクトップで試すとき: Web カメラ（VRC+ は要りません）
  - VR で試すとき: FT の機器と、PC のアプリ VRCFaceTracking（機器の値を VRChat に送るアプリ。Steam で配布されています）

FTG と、FTG が使う NDMF は、手順 1 で入れます。詳しい条件は「[動作環境](#動作環境)」にあります。

### 1. FTG を入れる

VCC（か ALCOM）で、アバターのプロジェクトに FTG を入れます。NDMF も一緒に入ります。

まず、リポジトリ（パッケージの配り元）を 2 つ追加します。

- 1 つ目（NDMF）: `https://vpm.nadena.dev/vpm.json`
- 2 つ目（FTG）: `https://kmnk.github.io/vpm-repos/index.json`

画像の赤い枠と番号は、手順の中の同じ番号の所です。この後の画像でも同じです。

1. VCC の **Settings** の画面を開き、上の ① **Packages** を押します。
2. ② **Add Repository** を押します。
3. 出てきた ③ **Repository Listing URL** の欄に、1 つ目の URL を入れます。
4. ④ **Add** を押します。
5. 確認の画面が出たら、**I Understand, Add Repository** を押します。**Installed Repositories** の一覧に、追加したリポジトリが出ます。
6. 2 つ目の URL でも、② から同じことをします。

![VCC の Settings の Packages でリポジトリを追加する](images/first-vcc.png)

画像は、2 つ目の URL を入れて、**Add** を押す前の画面です（VCC 2.4.5）。

次に、プロジェクトに FTG を入れます。

1. Unity でプロジェクトを開いていたら閉じます。
2. VCC のプロジェクトの一覧（**Projects**）で、アバターのプロジェクトの **Manage Project** を押します。パッケージの一覧が出ます。
3. **VRChat SDK - Avatars** の行のバージョンを見ます。3.10.6 より古ければ、その行に出ている新しいバージョンを選んで更新します。
4. **Face Tracking Generator** の行の右の **+** を押します。
5. Unity でプロジェクトを開きます。メニューバーの **Tools** に **Kmnk** があれば、FTG が入っています。

リポジトリを追加できないときは「[付録: zip から入れる](#付録-zip-から入れる)」を見てください。

### 2. FT の設定を作る

1. Unity のメニューバーの **Tools** → **Kmnk** → **Face Tracking Generator** を押します。FTG のウィンドウが開きます。
2. ウィンドウの説明が英語なら、右上の **Help** で **日本語** を選びます。この後の手順に書いた画面の文は、日本語のときのものです。
3. ① **Avatar name** に、設定の名前（アバターの名前など）を入れます。
4. ② **Create** を押します。**Settings file** に `avatar` と出れば、設定ができています。

![FTG のウィンドウで設定を作る](images/first-create.png)

### 3. アバターを入れて、自動で埋める

1. アップロードのときに使ったシーンを開きます。Hierarchy（シーンに置いたものの一覧のウィンドウ）に、アバターの名前があることを見ます。
2. FTG のウィンドウの「2. 設定を編集する」にある **Open Settings Editor** を押します。設定エディタが開きます。この後の操作は、設定エディタの **Avatar** タブで行います。
3. Hierarchy にあるアバターを、設定エディタの ① **Prefab** の欄へドラッグします。アバターの元のファイル（`.prefab`）が欄に入ります。
4. ② **Fill from Prefab** を押します。**Face mesh** の欄に顔の部品の名前が、下の一覧の一部にシェイプキーの名前が入ります。

![設定エディタの Prefab と Fill from Prefab](images/first-prefab.png)

画像では、アバターの名前と顔の部品の名前を灰色で隠しています。この後の画像でも同じです。

シェイプキーは、アバターの顔の形を少しずつ変える仕組みです。まばたき・口の開き・笑った目などが、それぞれ 1 つのシェイプキーになっています。名前が FTG の知っている名前と合えば、自動で入ります。

欄の下に「Prefab に入れられませんでした。」と出たときは、アバターの `.prefab` のファイルを自分で入れます。

1. Project ウィンドウ（プロジェクトのファイルの一覧）で、アバターを Hierarchy に置いたときに使った `.prefab` のファイルを探します。
2. そのファイルを、① **Prefab** の欄へドラッグします。

### 4. まばたきと口の開きを確かめる

設定エディタの一覧（**Face movements**）で、まばたきと口の開きにシェイプキーが入っているかを見ます。行の左が顔の動きの名前、右がその動きに使うシェイプキーです。

1. 設定エディタの左上の **Face view** のボタンを押します。アバターの顔だけを映すウィンドウが開くので、設定エディタと並べておきます。
2. 一覧を下へ見ていき、① まばたき（`eye.eyeBlinkLeft`・`eye.eyeBlinkRight`）と ② 口の開き（`jaw.jawOpen`）の右の欄を見ます。*Not set* は、まだ選んでいないという意味です。

![まばたきと口の開きの行](images/first-parts.png)

画像のアバターでは、まばたきは自動で入り（名前は隠しています）、口の開きは *Not set* のまま残っています。

① と ② のほかの行は、*Not set* のままでかまいません。エラーではなく、選んだ行だけが動きます。行の下の小さな文字と、青い **Perfect Sync** の印も、この章では気にしなくてかまいません。

**① か ② が *Not set* なら**、次のように自分で選びます。どれも入っていれば、この手順の後ろにある「`^ ^` の形を確かめる」へ進みます。

1. *Not set* の欄を押します。シェイプキーの一覧が開きます。
2. 一覧の上でマウスを動かします。指しているシェイプキーを動かした顔が、Face view に出ます。一覧の上の欄に文字を入れると、絞り込めます。
3. Face view の顔を見て、行に合うものを選びます。`eye.eyeBlinkLeft` は左目、`eye.eyeBlinkRight` は右目を閉じるもの、`jaw.jawOpen` は口を開けるものです。左右はアバターから見た向きなので、左目は画面の右側に見えます。
4. まばたきを選んだときは、**Fill from Prefab** をもう一度押します。笑った顔・怒った顔・悲しい顔のときの目にも、同じまばたきが入ります。押さないと、笑っている間などに目が閉じません。自分で選んだものは残ります。

片目ずつのシェイプキーが無いアバターでは、両目を閉じるものを左右の両方に選びます。片目を閉じても、両目が動きます。

**`^ ^` の形を確かめる**には、① と同じ **eye** のまとまりの、① より下にある `eye.joy.eyeBlinkLeft`・`eye.joy.eyeBlinkRight` の行を見ます。笑いながら目を閉じたときの目です。右の欄に入っているシェイプキーを、① のふだんのまばたきと見比べます。

| 入っているシェイプキー | 次にすること |
| --- | --- |
| ふだんのまばたきと違うもの | FTG が `^ ^` の形を見つけています。このまま「5. 保存して、Unity の中で動きを見る」へ進みます。 |
| ふだんのまばたきと同じもの | 欄を押し、一覧でマウスを動かして `^ ^` の形を探して選びます。片目ずつのものが無ければ、同じものを左右の両方に選びます。`^ ^` の形が無いアバターでは、そのままでかまいません。 |

ほかの動きも選びたくなったら「[シェイプキーを自分で選ぶ](#シェイプキーを自分で選ぶ)」を見てください。

### 5. 保存して、Unity の中で動きを見る

1. ① **Save** を押します。押すまで、選んだものは保存されません。保存すると、**Save** のボタンが灰色になります。
2. ② **Preview** タブを開きます。
3. ③ **Avatar in scene** の欄に、Hierarchy のアバターをドラッグします。
4. ④ **Start preview** を押します。ボタンが **Stop preview** に変わります。
5. ⑤ **Try expressions** の「笑って目を閉じる」を押し、Face view の顔を見ます。目が閉じれば、合っています。`^ ^` の形が入ったアバターでは、その形で閉じます。
6. 「口を開けて笑う」を押します。口が開けば、合っています。
7. 「ふつうの顔」を押します。
8. ボタンより下の **Inputs** にある `EyeClosedLeft` のスライダーを、右へ動かします。アバターの左目（正面から見て右側）が閉じれば、合っています。`EyeClosedRight` は右目です。
9. 見終わったら **Stop preview** を押します。アバターが元に戻ります。

![設定エディタの Preview タブ](images/first-preview.png)

画像は、保存した後の画面です。**Try expressions** のボタンの数は、シェイプキーを選んだ動きによって変わります。画像より多くてもかまいません。

まばたきに、両目を閉じるものを左右の両方に選んだアバターでは、どちらのスライダーでも両目が閉じます。

動かない所や、違う動きをする所があれば、次のように直します。

1. **Stop preview** を押します。
2. **Avatar** タブで、「[4. まばたきと口の開きを確かめる](#4-まばたきと口の開きを確かめる)」の行のシェイプキーを選び直します。
3. まばたきを選び直したときは、`eye.joy`・`eye.angry`・`eye.sad` で始まるまばたきの行も見ます。前のまばたきが残っていれば、新しく選んだものに替えます。`^ ^` の形が入った行は、そのままにします。
4. もう一度 **Save** を押します。
5. **Preview** タブに戻り、④ **Start preview** から、もう一度動きを見ます。

自分の顔で動くことは、手順 7 の VRChat の中で見ます。

### 6. アバターに付ける

1. FTG のウィンドウに戻り、① **Check** を押します。「Check: 指摘はありません。」と出れば、次へ進みます。指摘が出たら「[Check で指摘が出た](#check-で指摘が出た)」を見てください。
2. Hierarchy でアバターを選びます。② **Avatar in scene** に、そのアバターが入ります。
3. ③ **Add Settings Component** を押します。ボタンの下に「（アバターの名前）に設定のコンポーネントを付けました。」と出ます。
4. Unity のメニューバーの **File** → **Save** で、シーンを保存します。

![FTG のウィンドウで Check とアバターに付ける](images/first-attach.png)

コンポーネントは、Unity でアバターなどに付ける部品のことです。付いたかどうかは、Inspector（Hierarchy で選んだものの中身を見るウィンドウ）で見られます。**Face Tracking Generator Settings** があれば、付いています。

FT は、アップロードと Build & Test のときに、このコンポーネントが付いたアバターにだけ作られます。付け忘れても、エラーは出ず、顔が動かないだけです。

### 7. VRChat で試す

VR の FT の機器で試すときは、VRChat を起動する前に VRCFaceTracking を動かしておきます。

まず、試すアバターに着替えます。

1. アップロードのときと同じ VRChat SDK のウィンドウ（**VRChat SDK** → **Show Control Panel**）を開きます。
2. **Builder** タブの **Build & Test** を押します。アップロードせずに、自分の PC だけでアバターを試すためのボタンです。
3. ビルドが終わったら、VRChat を起動します。Web カメラで試すときは、VR ではなくデスクトップのモードで起動します。
4. Esc キーでメニュー（Quick Menu）を開き、大きなメニュー（Main Menu）に広げます。
5. **Avatars** の **SDK Test Avatars** にあるアバターに着替えます。前にアップロードしたアバターとは別に並びます。このアバターは、自分にだけ見えます。

Web カメラで試すときは、カメラを使う設定をオンにします。

1. Main Menu の **Settings** の **Tracking & IK** を開きます。
2. **Enable Selfie Expression** をオンにします。
3. Web カメラが複数あるときは、同じ所の **Current Webcam Device** で選びます。

顔が動くことを見ます。

1. ワールドの鏡の前に立ち、アバターの顔を見ます。
2. 声を出さずに、目を閉じたり、口を開けたりします。アバターのまばたきと口が同じように動けば、FT は動いています。
3. 口角を上げて笑ったまま、目を閉じます。`^ ^` の形のシェイプキーが入ったアバターでは、目がその形で閉じます。

声を出している間は、口は FT ではなく、声に合わせて動きます。目を開けて笑ったときは、アバターの目も開いたままです。

うまく動かないときは、次を見てください。

| 症状 | 読む所 |
| --- | --- |
| 顔が動かない | 「[顔が動かない](#顔が動かない)」 |
| まばたきと口は動くのに、`^ ^` の形にならない | 「[笑って目を閉じても形が変わらない](#笑って目を閉じても形が変わらない)」 |

FT は、アバターのメニュー（Expressions Menu。デスクトップでは R キー）の **Face Tracking** で、オン・オフできます。最初はオンです。

試して良ければ、いつもと同じ **Build & Publish** でアップロードします。ふだん使うアバターでも顔が動くようになります。

ここまでで、FT の最初の設定は終わりです。笑った顔や怒った顔をもっと作り込むときは、次の「仕組み」を読んでから「[表情を作る](#表情を作る)」へ進みます。

## 仕組み

この章では、カメラや機器が読んだ顔の動きが、アバターの顔に届くまでを説明します。

### できること

- デスクトップでは Web カメラ、VR では FT の機器で、アバターの顔を動かせます（「[デスクトップ（Selfie Expression）で使う](#デスクトップselfie-expressionで使う)」）。
- まばたき・口の開き・口角などの動きごとに、使うシェイプキーを選べます。
- `joy`・`angry`・`sad` のような [State](#用語集)（顔の切り替え先）を作れます。
- State ごとに、目や口の動きを替えられます。涙や頬の赤らみを、その State の間だけ出しておくこともできます。
- State が切り替わる条件（[Transition](#用語集)）を、Unity の Animator に似たグラフで書けます。
- Expressions Menu から、State を選べるようにできます。
- 条件や動かす量を、VR の機器とデスクトップで分けて書けます。

FT の設定は、アップロードと Play Mode のときに自動で作成されます。元のアバターのコントローラー、Expressions Menu、Expression Parameters は書き換えません。

### トラッキング値とシェイプキー

![トラッキング値がシェイプキーを動かすまでの流れ](images/overview.png)

VRChat は、顔の各部分がどのくらい動いているかを、VR の機器や Web カメラから 0〜1 の値で受け取ります。この値を[トラッキング値](#用語集)と呼びます。

トラッキング値は 102 個あり、名前は VRChat が決めています。たとえば左目を閉じると、`EyeClosedLeft`（左目の閉じ具合）が 1 に近づきます。FTG の画面では、**Key** の列がこの名前です。VRChat の Avatar Descriptor では Tracking Keys と呼びます。

FTG は、トラッキング値を [Face movement](#用語集) に当て、Face movement をアバターのシェイプキーに当てます。Face movement は、トラッキング値とシェイプキーの間に置く動きです。

Face movement の名前は、`eye.eyeBlinkLeft` のように「[Region](#用語集).名前」の形で、自分で付けられます。テンプレートには、[パーフェクトシンク](#シェイプキーを自分で選ぶ)の 52 の名前で入っています。

この対応を、2 つの設定ファイルに分けて持ちます。

- 表情の設定（`expression.jsonc`）: どのトラッキング値でどの Face movement を動かすか、どんな State があるか。別のアバターに持っていけます。
- アバターの設定（`avatar.jsonc`）: Face movement ごとに、このアバターのどのシェイプキーを動かすか

![左目を閉じたときに、トラッキング値がシェイプキーに届くまでの例](images/value-flow.png)

左目を閉じて `EyeClosedLeft` が 0.9 になったときの例です。

| State | 通る Face movement | 動くシェイプキー |
| --- | --- | --- |
| [neutral](#用語集)（ふだん） | `eye.eyeBlinkLeft` | ふだんのまばたき（90 動く） |
| `joy`（目の Region を上書きしているとき） | `eye.joy.eyeBlinkLeft` | 別のシェイプキー（目を弧の形にして閉じるものなど） |

動く量は、行の [Curve](#用語集) と、アバターの設定の [Scale](#用語集) で変えられます。

### neutral と State

[neutral](#用語集) は最初の State で、ほかの State に入っていないときの、ふだんの顔です。目・口などの [Region](#用語集) ごとに、トラッキング値が Face movement を動かします。

`joy` などの State に入ると、その State が上書きする Region だけ、動き方が替わります。上書きしない Region は、neutral のまま動きます。たとえば `joy` で目を上書きすると、`joy` の間は、まばたきで動くシェイプキーを、目を弧の形にして閉じるものに替えられます。

State は [State Machine](#用語集) の中にあり、Transition の条件で切り替わります。「左右の口角を上げる値がどちらも 0.8 を超えたら `joy` に入る」が、条件の例です。State Machine は複数並べられます。

声を出している間は、あご（jaw）・唇（lip）・舌（tongue）の Region の FT が止まり、VRChat のリップシンクで口が動きます。止める Region は、`expression.jsonc` の `stopWhileTalking` で決まっています。

### VR とデスクトップ

VR の機器とデスクトップの Selfie Expression では、同じ顔をしても値の出方が違うことがあります。FTG は、Transition・Curve・[Stop visemes](#stop-visemes) を機器ごとに書けます。書かなければ両方で同じです。書き方は「[VR とデスクトップで分ける](#vr-とデスクトップで分ける)」にあります。

### 詳しい資料

- 設定ファイルの書き方や内部の振る舞い（英語）: リポジトリの README（https://github.com/kmnk/VRChat_FaceTrackingGenerator ）
- トラッキング値を表情ごとに測るアプリ FT Measure: FT Measure のマニュアル（https://github.com/kmnk/ft-measure/blob/master/docs/manual-ja/README.md ）

内部の仕組みを知りたい人向けの補足です。設定するだけなら、読まなくてかまいません。

- Face movement とシェイプキーの対応は、アバターの Avatar Descriptor の Face Tracking（VRChat のネイティブ FT）に、[Blendshapes Set](#用語集) として書かれます。
- VRChat がシェイプキーを直接動かすので、トラッキング値をパラメータで同期しません。
- Transition の条件に使うトラッキング値だけは、VRChat の [Forward to Animator](#用語集) で Animator に渡します。

## シェイプキーを自分で選ぶ

自動で入らなかった動きや、別の形にしたい動きは、Face movement ごとにシェイプキーを選びます。設定エディタの **Avatar** タブで行います。

1. **Face view** を開いておきます。
2. Face movement の行の右の欄を押します。検索できるシェイプキーの一覧が開きます。
3. 一覧の上でマウスを動かします。指しているシェイプキーを 100 にした顔が、Face view に出ます。
4. 使うシェイプキーを選びます。
5. **Save** を押します。

選ばなかった Face movement は *Not set* のままで、使われません。その数は、一覧の見出し（**Face movements**）の右に出ます。

行の下の小さな文字は、その Face movement を動かすトラッキング値です（`EyeClosedLeft で動く` など）。*Not set* の行では、シェイプキーを選ぶと何で動くようになるかを表します。

**強すぎるシェイプキーを弱める**には、行の **[Scale](#用語集)**（0〜1、既定は 1）を下げます。このアバターの設定だけが変わります。

**Face movement を追加・変更する**には、次のようにします。

| すること | 操作 |
| --- | --- |
| 追加する | **+ Add Face Movement** を押します。Region の見出しの右の **+** でも同じです。 |
| 名前を変える | 右クリックして **Rename…** を選びます。2 つの設定の両方で変わります。 |
| 消す | ゴミ箱のボタン（画像を出せないときは **Del**）を押します。消せるのは、どの State も使わない Face movement です。 |

**パーフェクトシンク**は、ARKit が決めた 52 の名前のシェイプキーをアバターに用意して、顔を動かすやり方です。ARKit は、iPhone などで顔の動きを読む Apple の仕組みです。この 52 の名前が無いアバターでも、FTG は使えます。

青い **Perfect Sync** の印は、テンプレートの neutral に最初から入っている、この 52 の動きに付きます。State 用の動き（`eye.joy.eyeBlinkLeft` など）や、自分で追加した動きには付きません。

**シェーダーで顔を描くアバター**では、一覧にある、顔のメッシュのマテリアルのプロパティ（Float と Range）も選べます。State に合わせて、目や口を描き替えるのに使えます。

- 使えるのは、State の Fixed face movements だけです。
- プロパティを指しても、Face view の顔は変わりません。

### アバターの元のレイヤー

アバターには、元から顔を動かす仕組み（FX のコントローラーのレイヤー）が入っていることがあります。それを、FT の間どうするか決めます。

設定エディタの Avatar タブの **Layers** に、アバターのレイヤーが並びます。列のチェックを入れて、**Save** を押します。

| レイヤー | 入れるチェック |
| --- | --- |
| 手のジェスチャーで表情を変えるレイヤー | **Stop while FT** |
| 何もしなくても顔を動かすレイヤー（ずっとまばたきさせるものなど） | **Mute while FT** |
| Expressions Menu からだけ動かすレイヤー | 無し（そのままでかまいません） |

`Left Hand` と `Right Hand` という名前のレイヤーには、最初から **Stop while FT** が入っています。

ずっとまばたきさせるレイヤーを止めないと、FT のまぶたの上にまばたきが重なります。

## 表情を作る

「はじめての FT」で作った設定には、`joy`・`angry`・`sad` の 3 つの State が入っています。どの State でも、目は自分の目に合わせて開け閉めしたままで、閉じるときの形だけが替わります。`angry` と `sad` では、眉も動いたままになります。

| State | 目を閉じる動き | 出し続ける眉の動き |
| --- | --- | --- |
| `joy` | `eye.joy.eyeBlinkLeft`・`Right` | 無し |
| `angry` | `eye.angry.eyeBlinkLeft`・`Right` | 下げて寄せる（`brow.angry.browDownLeft`・`Right`） |
| `sad` | `eye.sad.eyeBlinkLeft`・`Right` | 内側を上げる（`brow.sad.browInnerUpLeft`・`Right`） |

表の名前は Face movement です。シェイプキーを当てると、その動きが出ます。Fill from Prefab は、次のように入れます。

- `joy` の目: 目を弧の形にして閉じるシェイプキーを、`笑い`・`Fcl_EYE_Joy` などの名前で探します。見つからなければ、ふだんのまばたきと同じものを入れます。
- ほかの動き: 合う名前のシェイプキーを探します。見つからなければ、ふだんの動きと同じものを入れます。それも無ければ、自分で選ぶまで *Not set* のままです。

ここでは `joy` を例に、State の顔の作り方と直し方を説明します。

### State Machine のウィンドウを開く

設定エディタの **State Machine** のボタンを押すと、State Machine のウィンドウが開きます。`Tools/Kmnk/Face Tracking State Machine` でも開けます。

![State Machine のウィンドウ](images/state-machine.png)

オレンジの State が、最初の State（neutral）です。画像では `joy` を選んでいて、右側にその設定が出ています。

### State の顔を作る

`joy` の、閉じた目の形を替える手順です。

1. 設定エディタの **Face view** のボタンで、顔を映すウィンドウを開いておきます。
2. 設定エディタの **Avatar** タブで、`eye.joy.eyeBlinkLeft`・`eye.joy.eyeBlinkRight` の右の欄を押します。
3. 目を弧の形にして閉じるシェイプキーなど、使いたいものを選びます。
4. 設定エディタの **Save** を押します。保存していない変更があるときは、State Machine のウィンドウの上にも **Save** が出ます。

State Machine のウィンドウのグラフで **joy** を選ぶと、右に State の設定が出ます。上の画像の、右側の **eye** の下にある 2 行が、閉じた目の設定です。

- 行は「トラッキング値 → Face movement」です。
- 「`EyeClosedLeft` → `eye.joy.eyeBlinkLeft`」の行があるので、`joy` の間に左目を閉じると、`eye.joy.eyeBlinkLeft` に当てたシェイプキーが動きます。

State を選ぶと、Face view にその State の顔が出ます。テンプレートの `joy` は、目を開けている間はふだんと同じ顔に見えます。

![Face view の joy の顔](images/face-view-joy.png)

画像のアバターは、ぽんでろさんの「しなの」ちゃん（https://booth.pm/ja/items/6106863 ）です。

目を閉じた顔は「[Preview で確認する](#preview-で確認する)」の「笑って目を閉じる」で見られます。

**Region ごとの動かし方**は、次の 3 つから選びます。

| 設定 | State の間の Region の動き |
| --- | --- |
| **Neutral** | ふだん（neutral）と同じように動きます。 |
| **Override** | その State 用の行で動きます。テンプレートの `joy` では、目の Region（eye）がこれです。 |
| **Off** | neutral の動きを止めます。`joy` で口の Region（lip）を Off にすると、`joy` の間は FT で口角や唇が動きません。 |

**Override の行を追加する**には、**+ Add Row** を押します。

- 別の State の行を写すときは、**Copy from** で State を選び、**Copy** を押します。
- 行の Movement で **Don't move** を選ぶと、そのトラッキング値で何も動かしません。
- 行の Movement で選べるのは、その行と同じ Region の Face movement だけです。

`joy` の間だけ使う Face movement は、先に作っておきます。

1. 設定エディタの Avatar タブの **+ Add Face Movement** を押します。
2. `lip.joy.mouthSmileLeft` のように、「Region.State.名前」の形で名前を入れて追加します。
3. 追加した行で、シェイプキーを選びます。

**頬の赤らみなどを、State の間ずっと出す**には、State Machine のウィンドウの **Fixed face movements** を使います。テンプレートの `joy` には、何も入っていません。

1. この欄の **+ Add Face Movement** で、`cheek.joy.blush` のような Face movement を追加します。
2. 出す量を 0〜100 で決めます。
3. 設定エディタの Avatar タブで、その Face movement にシェイプキーを当てます。
4. **Save** を押します。

`angry`・`sad` も同じ形です。目の Region を上書きし、眉を Fixed face movements で出しています。

### Transition の条件を変える

テンプレートの Transition は、入り方の 3 つの見本になっています。

| State | 使うトラッキング値 | 入る条件 | 出る条件 |
| --- | --- | --- | --- |
| `joy` | `MouthCornerPullLeft`・`Right` | 両方が 0.8 を超える | どちらかが 0.6 を下回る |
| `sad`（VR） | `MouthFrownLeft`・`Right` | 両方が 0.6 を超える | どちらかが 0.4 を下回る |
| `sad`（デスクトップ） | `MouthFrownLeft`・`Right` | 両方が 0.2 を超える | どちらかが 0.1 を下回る |
| `angry` | 無し（Transition を持ちません） | Expressions Menu で選ぶ | Expressions Menu で切る |

値は目安です。まず、次の手順で変えて試します。

1. State Machine のウィンドウの右上の **Input** で、使う機器を選びます。Web カメラなら **Desktop**、VR の機器なら **VR** です。変えた値は、選んだ機器だけに使われます。
2. Transition（State の間の線）を選びます。`joy` に入る条件なら、neutral から joy へ向かう矢印の線です。右に **Conditions** と条件の値が出ます。

![Transition を選んだ State Machine のウィンドウ](images/state-machine-transition.png)

3. 条件の値（[しきい値](#用語集)）を変えます。入りにくければ下げ、入りすぎるなら上げます。
4. 入る値を下げたときは、出る条件の値（joy から neutral へ向かう線）も、それより低くします。
5. **Save** を押します。

値の決め方に迷うときは、FT Measure で自分の顔を測る方法もあります（「[FT Measure で値の幅を見る](#ft-measure-で値の幅を見る)」）。

条件が 2 つ以上あるときの動きは、次のとおりです。

- 1 本の Transition に条件を並べると、すべて満たしたときに移ります（テンプレートの joy の入り方）。
- どれか 1 つで移るようにするには、同じ State の間に、Transition を条件ごとに作ります（テンプレートの joy の出方）。

### Preview で確認する

1. 設定エディタの **Preview** タブの **Avatar in scene** に、シーンのアバターを入れます。
2. デスクトップの動きを見るときは、**Device** で **Selfie Expression** を選びます。**None** のままだと、VR として動きます。
3. **Start preview** を押します。
4. スライダー（トラッキング値）を動かします。顔と State が変わります。
5. **Try expressions** のボタンを押します。崩れやすい表情に、スライダーが動きます。
6. **Stop preview** でアバターを元に戻します。

![Preview タブ](images/preview-tab.png)

同じ所を動かす Face movement が重なると、ボタンの下に重なりの数が、スライダーの下に警告が出ます。顔が崩れて見えるときは、警告のボタンで、シェイプキーを選び直すか、使わないようにします。

Play Mode は要りません。アバターは書き換えません。

### Live input で自分の顔で確認する

VR の機器があれば、Preview タブの **Live input** で、自分の顔でスライダーを動かせます。Web カメラ（Selfie Expression）では使えません。

1. VRChat を閉じます。
2. VRCFaceTracking を機器と一緒に動かします。
3. VRCFaceTracking の **Send Port** を、Live input の欄のポートに合わせます。どちらも、既定は 9000 です。
4. アバターの顔も動かすときは、**Start preview** を押しておきます。
5. Live input の **Start** を押します。値が届き始めると、ボタンの下にそのことが出て、スライダーが顔に合わせて動きます。
6. **Stop** で止めます。

Send Port を変えたときは、VRChat を起動する前に戻してください。

### Build & Test で確認する

設定を変えたら、「[7. VRChat で試す](#7-vrchat-で試す)」と同じ手順でビルドし、VRChat で確認します。

Transition の条件に合う顔をすると、その State に入り、上書きした Region と Fixed face movements がその State の顔になります。Expressions Menu の State Machine のサブメニューでその State を選んだときにも、同じ顔になります。

## AFK のアニメーション

AFK（VRChat で席を外している状態）の間に再生する、アニメーションのクリップを決めます。設定エディタの Avatar タブの **AFK animation (optional)** にあります。

Fill from Prefab で埋まっていれば、することはありません。空いている枠は、アバター自身の AFK のレイヤーのクリップで埋まります。

枠は 6 つあります。

| 枠 | 空のときの動き |
| --- | --- |
| **Action Loop**・**FX Loop** | AFK は作成されません。 |
| **Action Intro**・**Action Outro**・**FX Intro**・**FX Outro** | その部分を飛ばします。 |

Loop の 2 つがあれば AFK が作成され、AFK のトグルも Expressions Menu に入ります。AFK が要らないときは、Loop の枠を空にします。

## デスクトップ（Selfie Expression）で使う

Selfie Expression は、PC の Web カメラで顔の動きを読む VRChat の機能です。VR の機器が無くても、デスクトップのモードで FTG の表情を動かせます。

### 有効にする

1. VRChat をデスクトップのモードで起動します。
2. Main Menu の **Settings** の **Tracking & IK** を開きます。
3. **Enable Selfie Expression** をオンにします。
4. **Current Webcam Device** で、使う Web カメラを選びます。

重いときは、同じ所の **Selfie Expression Quality Level** で、読み取りの品質を下げます。

Web カメラの映像は PC の中で処理され、VRChat には送られません。

### 動くものと動かないもの

VRChat は、Selfie Expression がどのトラッキング値を送るかを公開していません。作者が 2026-11-16 に FT Measure で測った記録では、次のようでした。

| 顔の動き | 測った結果 |
| --- | --- |
| まばたき・眉・口の開き・口角・唇 | 表情に合わせて動きました。 |
| 頬を膨らませる | ほとんど動きませんでした。 |
| 舌 | 届きませんでした。 |
| 目線 | 0 のままでした。目線は、アバターの Eye Look の設定で動きます。 |

### State に入りにくいとき

笑っても `joy` に入らないときを例に説明します。テンプレートの `joy` は、左右の口角の値がどちらも 0.8 を超えると入ります。Web カメラでは、笑っても 0.8 まで届かないことがあります。

1. 設定エディタの **State Machine** のボタンで、State Machine のウィンドウを開きます。
2. 右上の **Input** を **Desktop** にします。
3. グラフで、neutral から joy へ向かう矢印の線を押します。
4. 右の **Conditions** の 2 つの 0.8 を、少し下げます（0.7 など）。
5. 0.6 以下まで下げるときは、joy から neutral へ向かう 2 本の線の 0.6 も、入る値より低くします。
6. **Save** を押します。
7. 「[7. VRChat で試す](#7-vrchat-で試す)」と同じ手順で、もう一度試します。

ふつうに話しているだけで `joy` に入るようになったら、下げすぎです。

FT Measure で、デスクトップで自分の顔を測ると、値の幅を見て決められます（「[FT Measure で値の幅を見る](#ft-measure-で値の幅を見る)」）。

## VR とデスクトップで分ける

VR の機器とデスクトップの Selfie Expression では、同じ顔でもトラッキング値の幅が違うことがあります。

機器ごとに書けるもの:

- Transition（条件にするトラッキング値と、比べる値）
- 行の [Curve](#用語集)
- State の Stop visemes

両方の機器で共有するもの:

- State の一覧
- Expressions Menu
- 行のトラッキング値と Face movement
- Fixed face movements

### 機器を切り替えて書く

1. State Machine のウィンドウの右上の **Input** で、書く機器（**VR** か **Desktop**）を選びます。ツールバーの下の帯に、どちらを書いているかが出ます。グラフには、その機器の Transition が出ます。

![Input を Desktop にした State Machine のウィンドウ](images/state-machine-desktop.png)

2. Transition を追加したり、条件を変えたりします。選んだ機器だけが変わります。

両方の機器で共通の Transition を変えると、2 つに分かれます。もう片方の機器は、元のまま残ります。

Preview がどちらの機器として動くかは、Preview タブの **Device** で決まります。

| Device | Preview で使う Transition と Curve |
| --- | --- |
| **Selfie Expression**・**Desktop (records)** | デスクトップのもの |
| 上の 2 つのほかの機器・**None** | VR のもの |

Live input の間は、**Device** の選択によらず VR として動きます。

### FT Measure で値の幅を見る

FT Measure は、自分の顔で、表情ごとにトラッキング値を測るアプリです。測った記録を FTG に読ませると、どのトラッキング値がどのくらい動くかを見て、しきい値を選べます。

FT Measure を使わなくても、FTG は使えます。記録は参考に見るだけで、FTG が作る設定は変わりません。

測り方は FT Measure のマニュアル（https://github.com/kmnk/ft-measure/blob/master/docs/manual-ja/README.md ）にあります。測った後は、次のように読ませます。

1. 設定エディタの **Devices** タブを開きます。
2. **Add VR recording** か **Add Desktop recording** を押し、記録のファイル（`.jsonl`）を選びます。`avatar.jsonc` の隣の `Measurements/` に写されます。
3. **Save** を押します。記録が設定に登録されます。

![記録が無いときの Devices タブ](images/devices-tab.png)

4. **Recorded faces** で、測った顔（**Face**）を選びます。トラッキング値ごとに、値の幅が出ます。

![記録を読ませた Devices タブ（VR の記録、mouth_smile の顔）](images/devices-recorded.png)

列は、**真顔**・**真顔で喋る**・**笑顔で喋る**・選んだ顔（見出しは顔の id）の順です。真顔より大きく動くトラッキング値が上に並び、ほとんど動かないものは薄く出ます。

画像の記録は、作者が 2026-11-16 に測ったものです。この記録では、`MouthCornerPullLeft` は、真顔で喋ると 0.57 まで、笑顔（mouth_smile）では 1.00 です。しきい値をこの間（0.8 など）にすると、真顔で喋っても入らず、笑うと入ります。

5. Preview タブの **Device** で、**VR (records)** か **Desktop (records)** を選びます。記録を読ませると出る選択肢です。スライダーの下に、その機器の値の幅が出ます。幅の外では黄色、機器が送らないトラッキング値はオレンジです。

![Device を VR (records) にした Preview タブ](images/preview-records.png)

## State Machine の詳しい設定

### State と Transition を追加する

State Machine のウィンドウのグラフで、次のように操作します。

| すること | 操作 |
| --- | --- |
| State を追加する | 空いた所を右クリックします。 |
| Transition を追加する | State を右クリックして **Make Transition** を選び、行き先の State を押します。 |
| 最初の State にする | State を右クリックして **Set as Default** を選びます。 |
| State を消す | State を右クリックして **Delete State** を選びます。 |
| State を動かす | ドラッグします。 |
| 拡大・縮小する | マウスホイールを回します。 |
| 全体を出す | **Frame All** を押します。 |
| 選んだ State を中央に出す | **F** キーを押します。何も選んでいなければ全体を出します。 |

### Expressions Menu から選べる State

State の **Selectable from menu** を入れると、Expressions Menu の State Machine のサブメニューに、その State のトグルが出ます。Expressions Menu で選んでいる間は、Transition が動きません。トグルを切ると、最初の State に戻ります。

### Stop visemes

State の **Stop visemes** を入れると、その State の間は、話しても声に合わせて口が動かなくなります。口の形を決めた State（舌を出すなど）で使います。

使えるのは、アバターの Avatar Descriptor の Lip Sync が、**Viseme Blend Shape** か **Viseme Blend Shape Face Tracking** のときです。

### Curve

行の **Curve** は、トラッキング値（横）に対して、Face movement をどのくらい動かすか（縦）を決める曲線です。押すと、Unity の曲線のウィンドウで編集できます。曲線の一番高い所が、その行で動かす最大の量になります。

Curve の行は、VRChat の Parameter Behavior という機能で動かします。数に上限があります。Curve の行を増やしたときは、**Face tracking cost** を見てください。State Machine のウィンドウで State を選ぶと、右側の一番下に出ます。

| 表示の色 | 意味 |
| --- | --- |
| 赤 | VRChat の上限を超えています。Curve の行を減らしてください。 |
| 黄色 | パフォーマンスランクが、一番良い [Excellent](#excellent-でなくなる) でなくなります。FT は動きます。 |

### 別の State Machine を並べる

State Machine は複数並べられます。別の State Machine の顔は、組み合わせて出せます。たとえば、表情の `Emotion` とは別に、頬の `Cheek` を作ります。`Cheek` に `blush`（頬の赤らみ）と `pale`（青ざめた顔）を置くと、どの表情とも組み合わせられます。

1. State Machine のウィンドウの左上の一覧で、**New State Machine…** を選びます。
2. 名前を入れて **OK** を押します。使えるのは、英字・数字・`_` です。
3. グラフの空いた所を右クリックして、State を追加します。
4. 追加した State を選び、**Selectable from menu** を入れます。Expressions Menu から、その State を選べるようになります。

2 つの State Machine が、同じ Region を上書きしないようにしてください。上書きすると、**Check** が指摘します。

## 画面ごとの説明

画面の名前から、何をするものかを調べるための章です。

### FTG のウィンドウ

`Tools/Kmnk/Face Tracking Generator`。

| 項目 | 説明 |
| --- | --- |
| Settings file | 使う設定（`avatar.jsonc`）。最後に選んだものを、プロジェクトごとに覚えます。 |
| Avatar name | **Create** で作成される設定の名前。プロジェクトごとに覚えます。 |
| Manual | このマニュアルを開きます。 |
| Help | 説明を日本語・英語・非表示に切り替えます。 |
| Create | 入れた名前で、テンプレートから設定を作成します。`Assets/Kmnk/FaceTrackingGenerator/Settings/<名前>/` に、2 つのファイルができます。 |
| Create from Folder… | **Share** で書き出したフォルダの表情の設定から、設定を作成します。 |
| Open Settings Editor | 設定エディタを開きます。 |
| Check | 保存した設定と、生成された FX のコントローラーを確認します。 |
| Avatar in scene | Settings Component を付けるアバター |
| Add Settings Component | アバターに Settings Component を付けます。 |
| Advanced: Generate files, Scenario check | 開くと、下の 2 つが出ます。 |
| Generate（Advanced） | 生成されたコントローラーと Prefab Variant を、`Assets/FaceTrackingGeneratorOutput/<名前>/` に書きます。アバターは書き換えません。 |
| Scenario check (Play Mode)（Advanced） | FTG を開発するときの確認に使う機能です。ふだんは使いません。 |

**Scenario check** は、**scenario .txt** にシナリオのファイルを選び、**Run scenario on the generated prefab** で顔を動かして記録します。

### 設定エディタ

`Tools/Kmnk/Face Tracking Settings Editor`（ウィンドウのタイトルは **FT Settings Editor**）。

- 上の行: **Settings file**・**Reload**・**Save**・**Share**
- その下: **Face view** と **State Machine** のボタン

| 項目 | 説明 |
| --- | --- |
| Reload | 設定をファイルから読み直します。 |
| Discard | 変更を捨てます。保存していない変更があるときに別の設定を開くと、確認のウィンドウに出ます。 |
| Save | 設定を保存します。保存すると、設定ファイルの `//` のコメントは消えます。 |
| Unsaved changes | 保存していない変更があるときに出ます（State Machine のウィンドウにも出ます）。 |
| Share | 表情の設定を、フォルダに書き出したり（**Export expression…**）、読み込んだり（**Import expression…**）します。 |
| Resume | VRChat SDK のビルドが失敗して止まったままのときに、ウィンドウを再開します。 |

**Share** は、アバターの設定を、書き出しも上書きもしません。保存していない変更があるときは選べません。先に **Save** を押します。

#### Avatar タブ

| 項目 | 説明 |
| --- | --- |
| Prefab | FT を付けるアバターのプレハブ（`.prefab` のファイル）。Hierarchy のアバターを入れると、元のプレハブが入ります。 |
| Fill from Prefab | プレハブから、設定を自動で埋めます（下の「Fill from Prefab が埋めるもの」）。 |
| Face mesh | 顔のメッシュ |
| Face movements | Face movement の一覧の見出し。右に、シェイプキーを選んだ数と Not set の数が出ます。 |
| Movement | 一覧の列。Face movement の名前 |
| Blendshape / Property | 一覧の列。当てるシェイプキーか、マテリアルのプロパティ |
| Menu | FT と AFK のトグルを入れる Expressions Menu（下の「Menu に入らないとき」） |
| FT toggle name / AFK toggle name | Expressions Menu に入れる FT と AFK のトグルの名前 |
| Submenu name (optional) | トグルと State Machine のサブメニューを入れる、サブメニューの名前。テンプレートの既定は `Face Tracking`。空にすると、Expressions Menu の直下に並び、元の項目と混ざります。 |
| AFK animation (optional) | AFK の間に再生するクリップ（「[AFK のアニメーション](#afk-のアニメーション)」） |
| Not set | シェイプキーを選んでいない Face movement |
| (not in mesh) / (not in materials) | 選んだものが、アバターに見つからないときに赤く出ます。選び直してください。 |
| 行の下の「〜 で動く」 | その Face movement を動かすトラッキング値。State の間だけ動くものには「（Emotion が joy のとき）」のように State が付きます。 |
| 行の下の「固定」 | State の Fixed face movements で出すもの |
| Perfect Sync | テンプレートの neutral に最初から入っている、パーフェクトシンクの動きに付く印 |
| unused | どの State も使わない Face movement に付く印 |
| Scale | 一覧の列。このアバターで Face movement を動かす量の補正（0〜1） |
| + Add Face Movement | Face movement を追加します。小さなウィンドウ（**New face movement**）の **Name** に `Region.名前` を入れ、**Add** を押します。やめるときは **Cancel** です。 |
| ゴミ箱 / Del | どの State も使わない Face movement を消します（ゴミ箱の絵を出せないときは Del と出ます）。 |
| Rename… | Face movement の名前を、2 つの設定の両方で変えます。小さなウィンドウ（**Rename face movement**）の **Rename** で決めます。 |
| Layers | アバターの元のレイヤーの一覧。上の欄で、見るコントローラー（**FX**・**Gesture**・**Action**）を選びます。 |
| Stop while FT | FT の間、そのレイヤーが新しく表情を出し始めないようにします。 |
| Mute while FT | FT の間、そのレイヤーを丸ごと止めます。FX だけにあります。 |
| Remove | FT の設定を作るときに、アバターからそのレイヤーを消します。元のコントローラーは変わりません。 |

**Prefab に入らないもの**は、プレハブから外したアバターと、FBX などのモデルのファイルから置いたアバターです。

**Fill from Prefab が埋めるもの**:

- 顔のメッシュと Expressions Menu: 見つかれば、選んであっても入れ直します。
- *Not set* の Face movement: 同じ名前のシェイプキーを入れます。
- *Not set* のまばたき・口角・`joy` の目: 多くのアバターに共通の名前（`vrc.blink_left`・`まばたき`・`笑い` など）も探します。
- 空いている AFK のアニメーションの枠: アバター自身の AFK のレイヤーのクリップを入れます。

**Menu に入らないとき**:

- **Menu** には、アバターの Expressions Menu か、そのサブメニューを選びます。空なら、一番上の階層に入ります。
- アバターに Expressions Menu が無いと、トグルと State Machine のサブメニューは入りません。**Check** が指摘します。
- メニューの項目がいっぱいのときも、入らないことがあります。Console に `notice: menu:` で始まる文が出ます。空きのあるサブメニューを選んでください。

**名前が変えられないとき**: 表情の設定の行で使っている Face movement は、Region（最初の `.` の前）を変えられません。

**Perfect Sync の印**: neutral から外した動きには付きません。

#### Preview タブ

| 項目 | 説明 |
| --- | --- |
| Avatar in scene | 顔を試すアバター。Hierarchy から入れます。 |
| Start preview / Stop preview | シーンのアバターで顔を試します。止めると元に戻ります。 |
| Device | スライダーの下に値の幅を出す機器（**None** は出しません）。VR とデスクトップのどちらで動くかも決まります（「[機器を切り替えて書く](#機器を切り替えて書く)」）。 |
| Menu | Expressions Menu で State を選んだときの顔を試します。 |
| Inputs | トラッキング値のスライダーの見出し |
| Reset | スライダーを 0 に戻します。 |
| Try expressions | 崩れやすい表情に、スライダーを合わせます。 |
| 重なり | 同じ所を動かす Face movement が重なった数 |
| 〜 を選び直す / 〜 を使わない | 重なりの警告のボタン。シェイプキーを選び直すか、割り当てを外します。 |
| Weights | 各シェイプキーを何が動かしているかを出します。 |
| Amount / Source | Weights の列。動いている量と、動かしているもの（トラッキング値か、State の Fixed face movements） |
| Live input（Start / Stop） | VRCFaceTracking の値でスライダーを動かします。**Port** は受けるポート |

**Try expressions** のボタンは、次のうち、表情の設定で使っている動きに合うものだけが出ます: **ふつうの顔**・**笑って目を閉じる**・**口を開けて笑う**・**口を大きく開ける**・**目を見開く**・**横を見る**。Help が日本語でないときは、英語の名前です。

#### Devices タブ

| 項目 | 説明 |
| --- | --- |
| Recordings | 記録の見出し。記録が無いときは、記録で何が分かるかが出ます。 |
| Add VR recording / Add Desktop recording | FT Measure の記録を `Measurements/` に写します。**Save** で設定に登録されます。 |
| × | 記録を外します。 |
| Recorded faces | 測った顔ごとの、トラッキング値の幅 |
| Face | 見る顔 |
| VR / Desktop | 見る記録の機器。State Machine のウィンドウの Input と一緒に切り替わります。 |

### State Machine のウィンドウ

`Tools/Kmnk/Face Tracking State Machine`（ウィンドウのタイトルは **FT State Machine**）。

| 項目 | 説明 |
| --- | --- |
| 左上の一覧 | 表示する State Machine を選びます。追加（**New State Machine…**）・名前の変更（**Rename "<名前>"…**）・削除（**Delete "<名前>"…**）もここです。 |
| New state machine / Rename state machine | 名前を入れる小さなウィンドウ。**OK** で決めます。 |
| Save | 設定を保存します。保存していない変更があるときに出ます。 |
| × | 行や条件を消します。 |
| + State Machine | State Machine が 1 つも無いときに、State Machine を作成します。 |
| + State | State を追加します。グラフの空いた所の右クリックの **Create State** でも追加できます。 |
| Input | 書く機器（VR か Desktop） |
| Frame All | グラフ全体を表示します。 |
| **F** キー | 選んだ State を中央に出します。何も選んでいなければ、全体を表示します。 |
| State | 選んだ State の名前。書き換えられます。最初の State には **(default)** と出ます。 |
| Selectable from menu | Expressions Menu から選べる State にします。 |
| Stop visemes | State の間、声に合わせて口を動かしません（リップシンクを止めます）。 |
| Regions | State の Region ごとの設定の見出し |
| Neutral / Override / Off | Region を neutral のまま・上書き・止める |
| + Add Row | 上書きする Region に行を追加します。追加できるトラッキング値が無いときは **(every key is written)** と出ます。 |
| Add Key・Remove Key | トラッキング値を追加・削除します。最初の State で、Region の見出しを右クリックすると出ます。 |
| Don't move | その行のトラッキング値で何も動かしません。 |
| Copy from / Copy | 写す元の State を選び、**Copy** で行を写します。 |
| Key / Movement / Curve | 行の列。トラッキング値の名前、動かす Face movement、Curve |
| New face movement… | Face movement を追加する小さなウィンドウを開きます。Movement の選択肢と、Fixed face movements の **+ Add Face Movement** のメニューにあります。 |
| Curve | 行の Curve（「[Curve](#curve)」） |
| Fixed face movements | State の間ずっと出す Face movement（0〜100） |
| Make Transition / Set as Default / Delete State | State の右クリックのメニュー |
| Duration | 選んだ Transition の移り変わりの秒数 |
| Transition | 選んだ Transition（どこからどこへ） |
| Conditions | 選んだ Transition の条件。**+ Add Condition** で条件を追加します。 |
| Remove Transition | 選んだ Transition を消します。 |
| Face tracking cost | この設定から生成されるものの数と、パフォーマンスランク。State を選ぶと、右側の一番下に出ます。 |
| Open Settings Editor | 設定が開かれていないときに、設定エディタを開きます。 |

**Face tracking cost** の数の上限です。

| 項目 | 上限 |
| --- | --- |
| Parameter Behaviors | 128（VRChat の上限） |
| Expression instructions | 2048（VRChat の上限） |
| Face Tracking Operations | 2000（超えると、[Excellent](#excellent-でなくなる) でなくなります） |

### Face view

`Tools/Kmnk/Face Tracking Face View`（ウィンドウのタイトルは **FT Face View**）。プレハブの顔を、シーンとは別に表示します。

| 場面 | 表示される顔 |
| --- | --- |
| シェイプキーの一覧でマウスを動かしている間 | 指しているシェイプキーを 100 にした顔 |
| Preview の間 | Preview の顔 |
| State を選んだとき | その State の顔 |

顔の見え方は、次の操作で変えられます。

| すること | 操作 |
| --- | --- |
| 顔を回す | ドラッグします。 |
| 見る高さを変える | **Height** を動かします。 |
| 向きを戻す | **Reset view** を押します。 |

### Settings Component

アバターに付くコンポーネントです。Inspector では **Face Tracking Generator Settings** と出ます。そこに、使う設定のファイルが出て、設定エディタで開けます。右上の **?** は、このマニュアルの GitHub のページを開きます。

## 用語集

| 言葉 | 意味 |
| --- | --- |
| トラッキング値 | VRChat が受け取る、顔の各部分の動きの量（0〜1）。`EyeClosedLeft`・`JawOpen` などの名前があり、画面では **Key** の列に出ます。 |
| Face movement | 表情の設定の中の動きの名前。`eye.eyeBlinkLeft` のように「Region.名前」。アバターの設定で、シェイプキーに当てます。 |
| Region | 目（eye）・口（lip）など、State が上書きする単位 |
| neutral | 最初の State。ほかの State に入っていないときの、Region ごとの動き |
| State | `joy` などの、顔の切り替え先。Region の上書きと、Fixed face movements を持ちます。 |
| State Machine | State と Transition のまとまり。複数並べられます。 |
| Transition | State から State への切り替え。トラッキング値の条件を持ちます。 |
| しきい値 | Transition の条件で、トラッキング値と比べる値 |
| Curve | トラッキング値に対する、Face movement を動かす量の曲線。一番高い所が最大の量（0〜1） |
| Scale | アバターごとの、Face movement を動かす量の補正 |
| Blendshapes Set | VRChat のネイティブ FT の、シェイプキーの組。FTG は Region と State ごとに生成します。 |
| Forward to Animator | トラッキング値を Animator のパラメータに渡す VRChat の機能。FTG は Transition の条件に使うトラッキング値だけを渡します。 |
| Forwarded Parameters | Forward to Animator で渡すパラメータの数。10 を超えると Excellent でなくなります。 |
| Excellent | VRChat のパフォーマンスランク（アバターの重さの評価）の一番良いランク |
| シェイプキー | アバターの顔などの形を変える仕組み。Unity と FTG の画面では Blendshape と出ます。 |
| プレハブ | アバターなどをまとめたファイル（`.prefab`） |
| Hierarchy | シーンに置いたものの一覧を出す、Unity のウィンドウ |
| Project | プロジェクトのファイルの一覧を出す、Unity のウィンドウ |
| Inspector | 選んだものの中身を出す、Unity のウィンドウ |
| Expressions Menu | VRChat でアバターを着たときに開くメニュー |

## 動作環境

- Unity 2022.3（VRChat の推奨バージョン）
- VRChat SDK - Avatars 3.10.6 以上
- NDMF 1.14.7 以上 2.0.0 未満（FTG と一緒に入ります）
- PC 版の VRChat。Android（Quest）版の VRChat では確認していません。

顔の動きを読む機器:

- デスクトップで使うとき: Web カメラ。VRChat の Selfie Expression で顔の動きを読みます（VRC+ は要りません）。
- VR で使うとき: FT の機器と VRCFaceTracking。Steam 版の 2026-11-02 の更新「Avalonia Update」以降が要ります。Steam 版は自動で更新されます。

## 入れ方

FTG は VPM のパッケージです。VCC か ALCOM で入れます。VCC で押す所は「[1. FTG を入れる](#1-ftg-を入れる)」にあります。

1. NDMF のリポジトリを追加します: `https://vpm.nadena.dev/vpm.json`
2. FTG のリポジトリを追加します: `https://kmnk.github.io/vpm-repos/index.json`
3. Unity でプロジェクトを閉じます。
4. パッケージの一覧で **Face Tracking Generator** を追加します。
5. Unity でプロジェクトを開き、メニューバーの `Tools/Kmnk/Face Tracking Generator` を開きます。

![FTG のウィンドウ](images/generator-window.png)

NDMF のリポジトリは Modular Avatar も配っていますが、FTG に要るのは NDMF だけです。Modular Avatar が入ったプロジェクトでも使えます。

リポジトリを追加できないときは、「[付録: zip から入れる](#付録-zip-から入れる)」を見てください。

## 更新と削除

### 更新のしかた

1. Unity でプロジェクトを閉じます。
2. VCC か ALCOM のパッケージの一覧で、新しいバージョンを選びます。

**Create** で作成された設定（`Assets/Kmnk/FaceTrackingGenerator/Settings/`）は、更新しても残ります。

`Packages/dev.kmnk.face-tracking-generator/` の中に、自分のファイルを置かないでください。更新で消えます。

### 消し方

1. Hierarchy でアバターを選びます。
2. Inspector の **Face Tracking Generator Settings** の名前を右クリックして、**Remove Component** を選びます。
3. Unity でプロジェクトを閉じます。
4. パッケージの一覧から Face Tracking Generator を外します。
5. 要らなければ、次のフォルダを消します。
   - `Assets/FaceTrackingGeneratorOutput/`: 生成されたもの
   - `Assets/Kmnk/FaceTrackingGenerator/Settings/`: 作った設定

## 困ったとき

### 顔が動かない

「はじめての FT」の後に動かないときは、上から順に見てください。

1. 着ているアバターが、**SDK Test Avatars** にあるものか。前にアップロードしたアバターは、アップロードし直すまで変わりません。
2. Expressions Menu の **Face Tracking** で、FT がオンになっているか。
3. デスクトップで試すとき: Main Menu の **Settings** の **Tracking & IK** で、**Enable Selfie Expression** がオンか。使う Web カメラが選ばれているか。
4. VR の機器で試すとき: VRCFaceTracking が動いているか。
5. Unity のアバターの Inspector に、**Face Tracking Generator Settings** が付いているか。無ければ「[6. アバターに付ける](#6-アバターに付ける)」に戻ります。
6. 設定エディタの Avatar タブで、まばたきと口の開きが *Not set* のままになっていないか。**Save** を押したか。*Not set* なら「[4. まばたきと口の開きを確かめる](#4-まばたきと口の開きを確かめる)」に戻ります。

Unity で直したときは、もう一度 **Build & Test** を押し、アバターに着替え直します。VRChat に FT の入力が無い間は、アバターの元の表情に戻ります。

それでも動かないときは、当てはまるものを見てください。

| 状況 | 理由と直し方 |
| --- | --- |
| 笑ったときなどに、目が閉じなくなる | 設定エディタの Avatar タブで、`eye.joy`・`eye.angry`・`eye.sad` の `eyeBlinkLeft`・`eyeBlinkRight` が *Not set* になっていないか見ます。なっていれば **Fill from Prefab** を押し、**Save** を押します。 |
| 口だけが動かない | 声を出している間は、口は FT ではなく、声に合わせて動きます。マイクに音が入っていないかも見てください。 |
| VR の機器で使う VRCFaceTracking が古い | Steam 版の 2026-11-02 の更新「Avalonia Update」より前のものは、値の送り方が違い、FTG は読めません。VRCFaceTracking を更新してください。 |
| アバターに、別の FT の設定が既にある（**Check** が指摘します） | Avatar Descriptor の Face Tracking に値があると、FTG はその値を残し、FTG の値を書きません。FTG の値にするには、下の手順で上書きします。 |

別の FT の設定を FTG の値で上書きする手順:

1. アバターのプロジェクトのフォルダの中の `Assets/Kmnk/FaceTrackingGenerator/Settings/<名前>/avatar.jsonc` を、メモ帳などで開きます。
2. `"overwriteFaceTracking": false` の `false` を、`true` に書き換えて保存します。
3. 設定エディタの **Reload** を押します。

### 笑って目を閉じても形が変わらない

1. 設定エディタの Avatar タブで、`eye.joy.eyeBlinkLeft`・`eye.joy.eyeBlinkRight` の右の欄を見ます。ふだんのまばたきと同じものが入っていれば、`^ ^` の形のものに選び直し、**Save** を押します。
2. Preview タブの「笑って目を閉じる」で、`^ ^` の形になるか見ます。
3. Preview ではなるのに VRChat でならないときは、「[State に入りにくいとき](#state-に入りにくいとき)」のとおりに値を下げます。笑ったときの値が、`joy` に入る値まで届いていないことがあります。

アバターに `^ ^` の形のシェイプキーが無ければ、形は変わりません。

### Check で指摘が出た

指摘には、英語で出るものと、そのままにしてよいものがあります。

| 指摘 | 対処 |
| --- | --- |
| `layer 'Left Hand' is not in FX`（`Right Hand` も同じ） | そのままで FT は作られます。次の手順へ進んでかまいません。 |
| `left/right:` で始まり `has no right side` で終わる | 左だけシェイプキーを選んでいます。右の行にも選びます。 |
| Face Tracking に、既に設定があります。 | 「[顔が動かない](#顔が動かない)」の「アバターに、別の FT の設定が既にある」を見てください。 |

設定エディタで直したときは、**Save** を押してから、もう一度 **Check** を押します。

`Left Hand` の指摘を消したいときは、設定エディタの Avatar タブの **Layers** で、その行の **Stop while FT** のチェックを外します。

表に無い指摘が出たときは、指摘の文にある名前（`eye.eyeBlinkLeft` など）の行を、設定エディタで見直してください。分からなければ、「[問い合わせ](#問い合わせ)」から指摘の文を添えて知らせてください。

### まばたきが重なる

アバターの元のレイヤーに、ずっとまばたきさせるレイヤーがあると、FT のまぶたの上に重なります。Avatar タブの **Layers** で、そのレイヤーを **Mute while FT** にして、**Save** を押してください。

neutral がまぶたを動かす（`EyeClosedLeft` か `EyeClosedRight` を使う）ときは、Avatar Descriptor の Eye Look のまばたきは重なりません。Eyelids Type が、自動で Face Tracking になります。

### Excellent でなくなる

Excellent は、VRChat のパフォーマンスランク（アバターの重さの評価）の一番良いランクです。Excellent でなくても FT は動きます。

| 原因 | 対処 |
| --- | --- |
| Transition の条件に使うトラッキング値が 10 を超えた（[Forwarded Parameters](#用語集)） | 条件に使うトラッキング値の種類を減らします。 |
| VR とデスクトップで Curve を分けた | **Face tracking cost** の数を見ます。 |

1 つの行でも Curve を機器で分けると、Blendshapes Set の数が 2 倍になり、Face Tracking Operations も増えます。

### 目線が動かない

目のボーンで目線を動かすアバターでは、設定を書き換えます。

1. アバターのプロジェクトのフォルダの中の `Assets/Kmnk/FaceTrackingGenerator/Settings/<名前>/avatar.jsonc` を、メモ帳などで開きます。
2. `"eyeGazeMode"` の `"FaceTracking"` を、次のどちらかに書き換えて保存します。
   - `"Both"`: シェイプキーとボーンの両方で動かす
   - `"BoneRotation"`: ボーンだけで動かす
3. 設定エディタの **Reload** を押します。

### ウィンドウが止まったまま

VRChat SDK がビルドしている間、設定エディタ・Face view・State Machine のウィンドウは止まります。ビルドが失敗して止まったままのときは **Resume** を押してください。

### NDMF の Manual Bake で FT が無い

NDMF の Manual Bake では、FTG はエラーで止まり、FT の設定が作成されません。Play Mode かアップロードで確認してください。

### Live input の後に VRChat で顔が動かない

Live input のために VRCFaceTracking の Send Port を変えたときは、VRChat を起動する前に戻してください。

## 問い合わせとライセンス

### 問い合わせ

不具合の報告と問い合わせは、BOOTH のメッセージか、GitHub の Issues（https://github.com/kmnk/VRChat_FaceTrackingGenerator/issues ）で受けます。返事ができないこともあります。

次のことには対応しません。

- アバターごとの設定を作ること
- シェイプキーの割り当ての代行
- 他の表情の改変のツールと組み合わせたときの振る舞い
- VRCFaceTracking と FT の機器の設定
- 2026-11-02 の「Avalonia Update」より前の VRCFaceTracking
- Unity 2022.3 以外
- Android 版の VRChat

### ライセンスと無保証

FTG は MIT ライセンスです（パッケージの `LICENSE.txt`）。無保証で、作者は使ったことで生じた損害の責任を負いません。使うかどうかは、ご自身の判断と責任でお願いします。

## 付録: zip から入れる

VCC か ALCOM に FTG のリポジトリを追加できないときは、zip から入れられます。

1. NDMF のリポジトリ（`https://vpm.nadena.dev/vpm.json`）を追加しておきます。
2. GitHub の Releases（https://github.com/kmnk/VRChat_FaceTrackingGenerator/releases ）から、`dev.kmnk.face-tracking-generator-<バージョン>.zip` をダウンロードします。
3. zip を、消さずに置いておけるフォルダに展開します。`package.json` がフォルダの直下に来ます。
4. VCC の **Settings** の **Packages** にある **User Packages** の **Add** で、展開したフォルダを選びます。
5. アバターのプロジェクトの **Manage Project** で **Face Tracking Generator** を追加します。

この入れ方では、新しいバージョンが出ても、一覧から更新できません。新しいバージョンの zip を展開し、User Packages を新しいフォルダに替えてください。

消し方は VCC で入れたときと同じです。
