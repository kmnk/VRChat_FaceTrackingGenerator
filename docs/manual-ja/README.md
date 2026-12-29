# Face Tracking Generator マニュアル

Face Tracking Generator（FTG）は、VRChat のアバターで使うフェイストラッキング（FT）の設定を作るツールです。FT を使うと、自分の顔の動きに合わせて、アバターの表情が動きます。

FTG は Unity の中で使います。VR 用の FT の機器を持っていなくても、デスクトップの VRChat と Web カメラがあれば始められます。

## はじめての FT（顔を動かすまで）

この章では、アバターのまばたきと口が、VRChat の中で自分の顔に合わせて動くところまで進めます。笑顔の目（にっこり笑って閉じた目）が用意されているアバターなら、笑って目を閉じたときだけ、その形で閉じるようにもできます。

必要なもの:

- アップロードしたことのあるアバターの Unity プロジェクト（VRChat Creator Companion（VCC）か ALCOM で作ったもの）
- VRChat SDK - Avatars 3.10.6 以上（「1. FTG を入れる」で確認します）
- PC 版の VRChat
- 顔の動きを読み取る機器（次のどちらか）
  - デスクトップで試すとき: Web カメラ（VRChat の有料プラン VRC+ は必要ありません）
  - VR で試すとき: FT の機器と、読み取った動きを VRChat に送る PC のアプリ VRCFaceTracking（Steam で配布されています）

FTG と、一緒に使う NDMF というツールは、「1. FTG を入れる」で入れます。対応するバージョンは「[動作環境](#動作環境)」にあります。

### 1. FTG を入れる

アバターのプロジェクトに、VCC か ALCOM で FTG を入れます。NDMF も一緒に入ります。ここでは VCC の画面で説明します。

まず、リポジトリ（FTG などのパッケージの配布元）を 2 つ追加します。

- 1 つ目（NDMF）: `https://vpm.nadena.dev/vpm.json`
- 2 つ目（FTG）: `https://kmnk.github.io/vpm-repos/index.json`

手順の ①、② は、画像の赤い枠の番号と対応しています。この後の画像も同じです。

1. VCC の **Settings** を開き、上の方にある ① **Packages** を押します。
2. ② **Add Repository** を押します。
3. 出てきた ③ **Repository Listing URL** の欄に、1 つ目の URL を入れます。
4. ④ **Add** を押します。
5. 確認の画面が出たら、**I Understand, Add Repository** を押します。**Installed Repositories** の一覧に、追加したリポジトリが出ます。
6. 2 つ目の URL も、② から同じように追加します。

![VCC の Settings にある Packages の画面](images/first-vcc.png)

画像は、2 つ目の URL を入力して、これから **Add** を押すところです（VCC 2.4.5）。

次に、プロジェクトに FTG を入れます。

1. Unity でプロジェクトを開いていたら、閉じます。
2. VCC の **Projects** の一覧で、使うプロジェクトの **Manage Project** を押します。パッケージの一覧が出ます。
3. **VRChat SDK - Avatars** のバージョンを見ます。3.10.6 より古ければ、同じ行で新しいものを選んで更新します。
4. **Face Tracking Generator** の行の右にある **+** を押します。
5. Unity でプロジェクトを開きます。メニューバーの **Tools** に **Kmnk** があれば、FTG が入っています。

> **うまくいかないとき:** FTG のリポジトリを追加できなければ、zip のファイルから入れられます。「[付録: zip から入れる](#付録-zip-から入れる)」を見てください。

### 2. FT の設定を作る

1. Unity のメニューバーの **Tools** → **Kmnk** → **Face Tracking Generator** を押します。FTG のウィンドウが開きます。
2. （説明が英語のときだけ）右上の **Help** で **日本語** を選びます。この後の手順は、日本語の画面で説明します。
3. ① **Avatar name** に、設定の名前を入れます。アバターの名前など、分かりやすいものにします。
4. ② **Create** を押します。**Settings file** に `avatar` と出れば、設定ができています。この欄に、入れた名前は出ません。

![設定を作るときの FTG のウィンドウ](images/first-create.png)

### 3. アバターを入れて、設定を自動で埋める

シェイプキーは、アバターの顔などの形を変える仕組みです。まばたき・口の開き・笑顔の目など、動きごとに用意されています。FTG は、よく使われている名前を手がかりに、合うものを自動で選びます。

1. アップロードのときに使ったシーン（アバターを置いた Unity のファイル）を開きます。置いてあるものの一覧が出る Hierarchy ウィンドウに、アバターの名前があることを確認します。
2. FTG のウィンドウの「2. 設定を編集する」にある **Open Settings Editor** を押します。設定エディタが開きます。この後は、**Avatar** タブで操作します。
3. Hierarchy から、① **Prefab** の欄へアバターをドラッグします。元になっているファイル（`.prefab`）が欄に入ります。
4. ② **Fill from Prefab** を押します。**Face mesh** の欄には顔の部品が、下の一覧には、見つかったシェイプキーが入ります。

![設定エディタの Prefab と Fill from Prefab](images/first-prefab.png)

画像では、アバターと顔の部品の名前を灰色で隠しています。この後の画像も同じです。

#### うまくいかないとき: 「Prefab に入れられませんでした。」と出る

この文が **Prefab** の欄の下に出たときは、`.prefab` のファイルを自分で入れます。

1. プロジェクトのファイルが並ぶ Project ウィンドウで、アバターを Hierarchy に置いたときに使った `.prefab` を探します。
2. 見つけたファイルを ① **Prefab** の欄へドラッグし、② **Fill from Prefab** を押します。

### 4. まばたきと口の開きを確かめる

設定エディタの一覧（**Face movements**）で、まばたきと口の開きにシェイプキーが入っているかを見ます。左が顔の動きの名前、右がその動きに使うシェイプキーです。

1. 設定エディタの左上にある **Face view** のボタンを押します。アバターの顔を映すウィンドウが開くので、横に並べておきます。
2. 一覧を下へたどり、① まばたき（`eye.eyeBlinkLeft`・`eye.eyeBlinkRight`）と ② 口の開き（`jaw.jawOpen`）を探します。
3. ① と ② の右の欄を見ます。シェイプキーの名前があれば選ばれていて、*Not set* なら選ばれていません。

![まばたきと口の開きの行](images/first-parts.png)

画像は、まばたきが自動で選ばれ、口の開きが *Not set* のままの例です。選ばれたシェイプキーの名前は、灰色で隠しています。

① と ② の欄にすべてシェイプキーが入っていれば、「笑顔の目を選ぶ」へ進みます。*Not set* があれば、先に「*Not set* の欄を選ぶ」の手順で選びます。

> **補足:** ほかの行は *Not set* のままでかまいません。エラーではなく、その動きを使わないという意味です。小さな文字や青い **Perfect Sync** の印も、この章では気にしなくて大丈夫です。

#### *Not set* の欄を選ぶ（① か ② が *Not set* のときだけ）

1. *Not set* の欄を押します。シェイプキーの一覧が開きます。
2. 名前にマウスを重ねて、Face view の顔を見ます。そのシェイプキーを使った顔が出ます。一覧の上の入力欄に文字を入れると、名前で絞り込めます。
3. `eye.eyeBlinkLeft` には左目、`eye.eyeBlinkRight` には右目を閉じるもの、`jaw.jawOpen` には口を開けるものを選びます。左右はアバターから見た向きなので、左目は画面の右側に見えます。
4. （片目ずつ閉じるシェイプキーが無いときだけ）両目を閉じるものを、左右どちらの行にも選びます。片目だけを閉じても、アバターは両目を閉じます。
5. （まばたきを選んだときだけ）**Fill from Prefab** をもう一度押します。笑った顔・怒った顔・悲しい顔のまばたきにも、同じものが入ります。自分で選んだシェイプキーは、押しても変わりません。

> **注意:** まばたきを選んだ後に **Fill from Prefab** を押し忘れると、笑っている間などに目を閉じても、アバターの目が閉じません。

#### 笑顔の目を選ぶ

① と同じ **eye** のまとまりの下の方に、笑って目を閉じたときに使う `eye.joy.eyeBlinkLeft`・`eye.joy.eyeBlinkRight` があります。この 2 つの欄を、① の普段のまばたきと見比べて、次の表のとおりに進みます。

| 欄の中身 | 次にすること |
| --- | --- |
| 普段のまばたきと違う | 笑顔の目が自動で選ばれています。「5. 保存して、Unity の中で動きを見る」へ進みます。 |
| 普段のまばたきと同じ | 欄を押して、笑顔の目になるシェイプキーを探します。片目ずつに分かれていなければ、左右に同じものを選びます。見つからなければ、このままでかまいません。 |

ほかの動きも選びたくなったら、「[シェイプキーを自分で選ぶ](#シェイプキーを自分で選ぶ)」を見てください。

### 5. 保存して、Unity の中で動きを見る

1. ① **Save** を押します。ボタンが灰色になれば、保存できています。押すまで、選んだ内容は保存されません。
2. ② **Preview** タブを開きます。
3. ③ **Avatar in scene** の欄に、Hierarchy からアバターをドラッグします。
4. ④ **Start preview** を押します。ボタンが **Stop preview** に変わります。
5. ⑤ **Try expressions** の「笑って目を閉じる」を押し、Face view で目が閉じるかを見ます。笑顔の目を選んであれば、にっこりした形で閉じます。
6. 「口を開けて笑う」を押し、口が開くかを見ます。
7. 「ふつうの顔」を押して、普段の顔に戻します。
8. 下の **Inputs** にある `EyeClosedLeft` のスライダーを右へ動かします。アバターの左目（正面から見て右側）が閉じれば、正しく選べています。同じように、`EyeClosedRight` で右目も試します。
9. 見終わったら **Stop preview** を押します。アバターが元に戻ります。

![設定エディタの Preview タブ](images/first-preview.png)

画像は、保存した後の画面です。どの動きにシェイプキーを選んだかによって、**Try expressions** のボタンが画像より多く並ぶことがあります。

自分の顔に合わせて動くかどうかは、「[7. VRChat で試す](#7-vrchat-で試す)」で確認します。

> **例外:** 左右どちらの行にも両目を閉じるシェイプキーを選んだアバターでは、スライダーを片方だけ動かしても両目が閉じます。

#### うまくいかないとき: 動かない、または思ったのと違う動きをする

1. **Stop preview** を押します。
2. **Avatar** タブで、「[4. まばたきと口の開きを確かめる](#4-まばたきと口の開きを確かめる)」と同じように、うまく動かない行を選び直します。
3. （まばたきを選び直したときだけ）`eye.joy`・`eye.angry`・`eye.sad` で始まるまばたきの行も見ます。前のシェイプキーが残っていれば、新しいものに替えます。笑顔の目を選んだ行は、そのままにします。
4. もう一度 **Save** を押します。
5. **Preview** タブに戻り、④ **Start preview** から試し直します。

### 6. アバターに設定を付ける

アバターに、設定のコンポーネント（Unity でアバターなどに付ける部品）を付けます。FT の設定は、アップロードのときや「7. VRChat で試す」の Build & Test のときに、これを付けたアバターだけに組み込まれます。

> **注意:** 付け忘れると、エラーも出ないまま、顔が動きません。

1. FTG のウィンドウに戻り、① **Check** を押します。「Check: 指摘はありません。」と出れば、次へ進みます。指摘が出たら「[Check で指摘が出た](#check-で指摘が出た)」を見てください。
2. Hierarchy でアバターを選びます。選んだアバターが、② **Avatar in scene** に自動で入ります。
3. ③ **Add Settings Component** を押します。ボタンの下に「（アバターの名前）に設定のコンポーネントを付けました。」と出ます。
4. Unity のメニューバーの **File** → **Save** で、シーンを保存します。

![Check のボタンと、設定のコンポーネントを付ける欄](images/first-attach.png)

付いたかどうかは、Hierarchy でアバターを選ぶと分かります。Inspector ウィンドウに **Face Tracking Generator Settings** があれば、正しく付いています。

### 7. VRChat で試す

#### 試すためのアバターに着替える

1. アップロードのときと同じように、**VRChat SDK** → **Show Control Panel** でウィンドウを開きます。
2. **Builder** タブの **Build & Test** を押します。アップロードせずに、自分の PC の中だけで試すためのボタンです。
3. （VR で試す人だけ）VRChat より先に、VRCFaceTracking を起動しておきます。
4. ビルドが終わったら、VRChat を起動します。Web カメラを使う場合は、VR ではなくデスクトップのモードにします。
5. Quick Menu を開き（デスクトップでは Esc キー）、大きな Main Menu に広げます。
6. **Avatars** の **SDK Test Avatars** から、作ったアバターを選んで着替えます。ここに並ぶアバターは自分にだけ見え、前にアップロードしたものとは別です。

#### Web カメラを使えるようにする（Web カメラで試す人だけ）

1. Main Menu の **Settings** の **Tracking & IK** を開きます。
2. **Enable Selfie Expression** をオンにします。
3. （カメラが複数あるときだけ）同じ画面の **Current Webcam Device** で、使うものを選びます。

#### 自分の顔で動かす

1. ワールドの鏡の前に立ちます。
2. 声を出さずに、目を閉じたり、口を開けたりします。アバターも同じように動けば、FT が動いています。声を出している間の口は、FT ではなく声に合わせて動きます。
3. 口角を上げて笑ったまま、目を閉じます。笑顔の目を選んであれば、アバターの目がにっこりした形で閉じます。目を開けて笑ったときは、アバターの目も開いたままです。

#### うまくいかないとき: 顔が動かない、笑顔の目にならない

| 症状 | 読む所 |
| --- | --- |
| 顔が動かない、笑ったときなどに目が閉じなくなる | 「[顔が動かない](#顔が動かない)」 |
| まばたきと口は動くのに、笑顔の目にならない | 「[笑って目を閉じても笑顔の目にならない](#笑って目を閉じても笑顔の目にならない)」 |

#### アップロードする

問題が無ければ、いつもと同じように **Build & Publish** でアップロードします。これで、普段使うアバターでも顔が動くようになります。

最初の設定は、ここまでで終わりです。笑った顔や怒った顔を作り込みたいときは、次の「仕組み」を読んでから「[表情を作る](#表情を作る)」へ進みます。

> **補足:** FT は、アバターのメニュー（Expressions Menu。デスクトップでは R キーで開きます）で、**Face Tracking** の中の **FaceTrack** を押すとオン・オフできます。最初はオンです。

## 仕組み

読み取った顔の動きが、アバターに伝わるまでの流れを説明します。

### できること

- デスクトップでは Web カメラ、VR では FT の機器を使って、アバターの顔を動かせます（「[デスクトップ（Selfie Expression）で使う](#デスクトップselfie-expressionで使う)」）。
- まばたき・口の開き・口角などの動きごとに、使うシェイプキーを選べます。
- 笑顔の `joy`、怒った顔の `angry`、悲しい顔の `sad` のように、切り替えて使う顔の状態（[State](#用語集)）を作れます。
- 目や口の動き方を State ごとに変えたり、涙や頬の赤らみを出したりできます。
- State が切り替わる条件（[Transition](#用語集)）を、図の上で線をつないで設定できます。Unity の Animator に似た画面です。
- Expressions Menu から State を選べるようにできます。
- 切り替わる条件や動かす量を、VR とデスクトップで別々に設定できます。

FT の設定は、アップロードするときと、Unity の Play Mode（再生ボタンを押して動かすモード）に入るときに、自動でアバターに組み込まれます。元からあるファイル（Animator のコントローラー、Expressions Menu、Expression Parameters）は書き換えません。

### トラッキング値とシェイプキー

![トラッキング値がシェイプキーを動かすまでの流れ](images/overview.png)

VRChat は、顔の各部分がどのくらい動いているかを、0〜1 の値で受け取ります。この値を[トラッキング値](#用語集)と呼びます。

トラッキング値は 102 個あり、名前は VRChat が決めています。FTG の画面では **Key** の列に出ます。VRChat の Avatar Descriptor（アバターの基本の設定をするコンポーネント）では、Tracking Keys と呼ばれています。

> **具体例:** `EyeClosedLeft` は、左目の閉じ具合を表すトラッキング値です。目を閉じると 1 に近づきます。

FTG では、トラッキング値とシェイプキーを直接結び付けず、間に [Face movement](#用語集) を挟みます。これは、「左目のまばたき」のような顔の動きに、1 つずつ名前を付けたものです。どのトラッキング値で動かすかと、どのシェイプキーを使うかを、別々に決められます。

Face movement の名前は、`eye.eyeBlinkLeft` のように「[Region](#用語集).名前」の形で、自分で付けられます。使えるのは、英字・数字・`_` です。Region は、顔を目や口などに分けた、それぞれの部分のことです。

**Create** で作った設定には、ひな形（テンプレート）として、[パーフェクトシンク](#シェイプキーを自分で選ぶ)の 52 個の名前が最初から入っています。

結び付けは、2 つの設定ファイルに分けて保存されます。

- 表情の設定（`expression.jsonc`）: どのトラッキング値で、どの Face movement を動かすか。State もここに入ります。このファイルは、別のアバターでも使えます。
- アバターの設定（`avatar.jsonc`）: それぞれの Face movement に、どのシェイプキーを使うか。アバターごとに作ります。

シェイプキーが動く量は、表情の設定の [Curve](#用語集) と、アバターの設定の [Scale](#用語集) で変えられます。

#### 具体例: 左目を閉じたとき

左目を閉じて、`EyeClosedLeft` が 0.9 になったとします。動くシェイプキーは、そのときの State で変わります。

![左目を閉じたときに、トラッキング値がシェイプキーに届くまでの例](images/value-flow.png)

| State | 使われる Face movement | 動くシェイプキー |
| --- | --- | --- |
| [neutral](#用語集)（普段の顔） | `eye.eyeBlinkLeft` | 普段のまばたき（最大 100 のうち 90 まで動きます） |
| `joy`（目の動き方を変えてあるとき） | `eye.joy.eyeBlinkLeft` | `joy` 用に選んだもの（笑顔の目など。同じく 90 まで動きます） |

### neutral と State

[neutral](#用語集) は最初の State で、普段の顔に当たります。どのトラッキング値でどの Face movement を動かすかは、目（eye）や唇（lip）などの [Region](#用語集) ごとに決まっています。

`joy` などに切り替わることを、「State に入る」と言います。切り替わっている間は、その State で上書きした Region だけが別の動き方になり、ほかは neutral と同じように動きます。

State と、切り替えの条件である Transition をまとめたものが、[State Machine](#用語集) です。State Machine は複数作って、同時に使えます。

> **具体例:** 「左右の口角の上がり具合が、どちらも 0.8 を超えたら `joy` に入る」という Transition を作り、`joy` で目を上書きしておきます。すると、笑って目を閉じたときは、普段のまばたきではなく、笑顔の目で閉じるようにできます。

声を出している間だけは、口の動き方が変わります。あご（jaw）・唇（lip）・舌（tongue）の FT が止まり、代わりに VRChat のリップシンク（声に合わせて口を動かす機能）が働きます。どの Region を止めるかは、`expression.jsonc` の `stopWhileTalking` で決まっています。

### VR とデスクトップ

VR の FT の機器と、デスクトップの Selfie Expression（Web カメラを使う VRChat の機能）では、同じ顔をしてもトラッキング値が違うことがあります。そのため、Transition・Curve・[Stop visemes](#stop-visemes)（リップシンクを止める設定）は、VR とデスクトップで分けられます。分けなければ、どちらにも同じものが使われます。やり方は「[VR とデスクトップで分ける](#vr-とデスクトップで分ける)」にあります。

### 詳しい資料

- 設定ファイルの書き方と内部の動き（英語）: リポジトリの README（https://github.com/kmnk/VRChat_FaceTrackingGenerator ）
- トラッキング値を測るアプリ FT Measure の使い方: マニュアル（https://github.com/kmnk/ft-measure/blob/master/docs/manual-ja/README.md ）

#### 内部の仕組み（知りたい人だけ）

設定するだけなら、読まなくてかまいません。

- Face movement とシェイプキーの対応は、Avatar Descriptor の Face Tracking（VRChat が標準で備えている FT の機能）に、[Blendshapes Set](#用語集) として書き込まれます。
- シェイプキーは VRChat が直接動かします。FTG が、トラッキング値を Expression Parameters で同期することはありません。
- Transition の条件に使うトラッキング値だけは、VRChat の [Forward to Animator](#用語集) という機能で Animator に渡します。

## シェイプキーを自分で選ぶ

シェイプキーが自動で入らなかったときや、別のものに替えたいときは、設定エディタの **Avatar** タブで選びます。

1. **Face view** を開いておきます。
2. Face movement の行の右にある欄を押します。シェイプキーの一覧が開きます。名前で検索もできます。
3. 名前にマウスを重ねると、そのシェイプキーを 100 にした顔が Face view に出ます。
4. 顔を見て、使うものを選びます。
5. **Save** を押します。

#### 一覧の表示の意味

シェイプキーを選んでいない Face movement は、*Not set* と出て、使われません。その数は、一覧の見出し（**Face movements**）の右に出ます。

行の下の小さな文字は、「`EyeClosedLeft` で動く」のように、何の値で動くかを表しています。*Not set* の行では、シェイプキーを選んだ後に使われる値が分かります。

#### 動きが強すぎるとき

行の **[Scale](#用語集)**（0〜1、既定は 1）を下げます。変わるのは、このアバターだけです。

#### Face movement の追加と変更

| すること | 操作 |
| --- | --- |
| 追加する | **+ Add Face Movement** を押します。Region の見出しの右にある **+** からも追加できます。 |
| 名前を変える | 行を右クリックして **Rename…** を選びます。表情の設定とアバターの設定の両方に反映されます。 |
| 消す | ゴミ箱のボタンを押します。ゴミ箱の絵を表示できないときは **Del** と出ます。消せるのは、どの State でも使っていないものだけです。 |

#### パーフェクトシンクとの関係

パーフェクトシンクは、決まった名前の 52 個のシェイプキーを用意して、顔を動かすやり方です。名前は、iPhone などで顔の動きを読み取る Apple の仕組み（ARKit）に合わせてあります。52 個がそろっていないアバターでも、FTG は使えます。

青い **Perfect Sync** の印が付くのは、テンプレートの neutral に最初から入っている、パーフェクトシンクと同じ名前の、52 個の Face movement です。State 用のもの（`eye.joy.eyeBlinkLeft` など）や、自分で追加したものには付きません。

#### シェーダーで目や口を描いているアバターの場合

シェーダー（見た目を描くプログラム）で目や口を描いているアバターでは、シェイプキーのほかに、マテリアルのプロパティも選べます。State に合わせて絵を変えたいときに使います。一覧には、**Face mesh** で選んだ部品のマテリアルから、Float と Range のプロパティが出ます。

- 使えるのは、State の **Fixed face movements**（State の間ずっと出しておく動き）の中だけです。
- 一覧でマウスを重ねても、Face view の顔は変わりません。

### アバターに元からあるレイヤー

アバターには、手のジェスチャーで表情を変えるなど、顔を動かす仕組みが元から入っていることがあります。この仕組みは、FX という Animator のコントローラーの中に、「レイヤー」として入っています。FT が動いている間に止めるかどうかを、レイヤーごとに決められます。

設定エディタの Avatar タブにある **Layers** に、レイヤーが並びます。次の表を見て、当てはまる列にチェックを入れ、**Save** を押します。

| レイヤーの働き | 入れるチェック |
| --- | --- |
| 手のジェスチャーで表情を変える | **Stop while FT** |
| 自動のまばたきなど、何もしなくても顔を動かす | **Mute while FT** |
| Expressions Menu で操作したときだけ動く | 無し（そのままでかまいません） |

`Left Hand` と `Right Hand` には、最初から **Stop while FT** のチェックが入っています。

自動のまばたきを止めないと、FT によるまばたきと重なることがあります（「[まばたきが重なる](#まばたきが重なる)」）。

## 表情を作る

「はじめての FT」で作った設定には、`joy`・`angry`・`sad` の 3 つの State が入っています。どの State でも、アバターの目は自分のまばたきに合わせて開閉します。閉じたときの形は、State ごとに変えられます。`angry` と `sad` では、眉のシェイプキーが入っていれば、眉の形も変わります。

| State | 目を閉じる動き | 眉の形 |
| --- | --- | --- |
| `joy` | `eye.joy.eyeBlinkLeft`・`eye.joy.eyeBlinkRight` | 普段と同じ |
| `angry` | `eye.angry.eyeBlinkLeft`・`eye.angry.eyeBlinkRight` | 下げて寄せる（`brow.angry.browDownLeft`・`brow.angry.browDownRight`） |
| `sad` | `eye.sad.eyeBlinkLeft`・`eye.sad.eyeBlinkRight` | 内側を上げる（`brow.sad.browInnerUpLeft`・`brow.sad.browInnerUpRight`） |

表の `eye.joy.eyeBlinkLeft` などは、Face movement の名前です。選んだシェイプキーが、その State の間に使われます。

**Fill from Prefab** を押すと、シェイプキーが次のように自動で入ります。

- `joy` の目: 笑顔の目を、`笑い`・`Fcl_EYE_Joy` などの名前で探します。見つからなければ、普段のまばたきと同じものが入ります。
- そのほか: 合う名前のシェイプキーを探します。見つからなければ、普段の顔で同じ動きに使っているシェイプキーが入ります。それも無いときと、`sad` の眉で見つからないときは、自分で選ぶまで *Not set* のままです。

この章では、`joy` を例に、作り方と直し方を説明します。`angry` や `sad` の顔も、同じ操作で変えられます。ただし、`angry` には Transition が無いので、自分の顔で切り替えたいときは追加します（「[State と Transition を追加する](#state-と-transition-を追加する)」）。

### State Machine のウィンドウを開く

設定エディタの **State Machine** のボタンを押します。Unity のメニューバーの **Tools** → **Kmnk** → **Face Tracking State Machine** からも開けます。

![State Machine のウィンドウ](images/state-machine.png)

画像は、`joy` を選んだところです。右側に、その設定が出ています。

オレンジ色の箱が、最初の State（neutral）です。緑の **Menu** の箱から点線がつながっている State は、Expressions Menu からも選べます。

### State の顔を作る

#### 閉じた目の形を変える

`joy` の間に目を閉じたときの形を変えます。

1. 設定エディタの **Face view** のボタンを押して、顔を映すウィンドウを開いておきます。
2. **Avatar** タブで、`eye.joy.eyeBlinkLeft`・`eye.joy.eyeBlinkRight` の右の欄を押します。
3. 笑顔の目など、使いたいシェイプキーを選びます。
4. **Save** を押します。保存していない変更があるときは、State Machine のウィンドウの上にも同じボタンが出ます。

#### State の設定の見方

State Machine のウィンドウで、図の中の State を選ぶと、右側に設定が出ます。**Regions** の行には、「どのトラッキング値で、どの Face movement を動かすか」が書いてあります。

> **具体例:** `joy` では、**eye** の下にある 2 行が、目を閉じたときの設定です。**Key** が `EyeClosedLeft`、**Movement** が `eye.joy.eyeBlinkLeft` の行は、`joy` の間に左目を閉じると、`eye.joy.eyeBlinkLeft` に選んだシェイプキーが動くことを表します。

State を選ぶと、Face view の顔も変わります。ただし、テンプレートの `joy` が変えるのは閉じた目の形だけなので、目を開けている間は普段と同じ顔に見えます。目を閉じた顔は、「[Preview で確認する](#preview-で確認する)」の「笑って目を閉じる」で見られます。

![Face view の joy の顔](images/face-view-joy.png)

画像のアバターは、ぽんでろさんの「しなの」ちゃん（https://booth.pm/ja/items/6106863 ）です。

#### Region ごとに動かし方を選ぶ

State を選ぶと右側に出る **Regions** で、Region ごとに次の 3 つから選びます。

| 設定 | 動き方 |
| --- | --- |
| **Neutral** | 普段の顔（neutral）と同じように動きます。 |
| **Override** | 下に追加した行のとおりに動きます。行に無いトラッキング値は、neutral と同じように動きます。 |
| **Off** | neutral の動きを止めます。 |

> **具体例:** テンプレートの `joy` では、目（eye）が **Override** です。唇（lip）を **Off** に変えると、`joy` の間は、FT による口角や唇の動きが止まります。

**Override** にした Region には、**+ Add Row** で行を追加します。

- 別の State の行を使いたいときは、**Copy from** でコピー元を選び、**Copy** を押します。同じ Region の行がコピーされます。
- 行の **Movement** で **Don't move** を選ぶと、その行のトラッキング値では何も動かなくなります。
- 選べる Face movement は、行と同じ Region のものだけです。

#### State 専用の Face movement を作る

`joy` だけで使う Face movement が欲しいときは、行を追加する前に作っておきます。

1. 設定エディタの Avatar タブで、**+ Add Face Movement** を押します。
2. 「Region.State.名前」の形で、名前を入力して追加します。たとえば `lip.joy.mouthSmileLeft` です。
3. 追加された行で、シェイプキーを選びます。
4. State Machine のウィンドウで、その Region を **Override** にし、**+ Add Row** でトラッキング値を選んで行を追加します。行の **Movement** で、作った Face movement を選びます。同じトラッキング値の行が既にあれば、その行の **Movement** を替えます。
5. **Save** を押します。

#### State の間ずっと出しておく動きを追加する

頬の赤らみなど、State に入っている間ずっと出しておきたい動きは、State Machine のウィンドウの **Fixed face movements** に追加します。テンプレートの `joy` には何も入っていません。

1. **Fixed face movements** の **+ Add Face Movement** を押し、**New face movement…** を選んで、名前を付けて追加します。たとえば `cheek.joy.blush` です。名前の欄に最初から入っている `eye.joy.` は、消してから入力します。
2. どのくらい出すかを、0〜100 で決めます。
3. 設定エディタの Avatar タブで、使うシェイプキーを選びます。
4. **Save** を押します。

> **具体例:** テンプレートの `angry` と `sad` では、眉の形を **Fixed face movements** で決めています。

### Transition の条件を変える

テンプレートの 3 つの State は、それぞれ違う方法で切り替わります。自分で決めるときの見本にしてください。

| State | 使うトラッキング値 | 入る条件 | 出る条件 |
| --- | --- | --- | --- |
| `joy` | `MouthCornerPullLeft`・`MouthCornerPullRight` | 両方が 0.8 を超える | どちらかが 0.6 を下回る |
| `sad`（VR） | `MouthFrownLeft`・`MouthFrownRight` | 両方が 0.6 を超える | どちらかが 0.4 を下回る |
| `sad`（デスクトップ） | `MouthFrownLeft`・`MouthFrownRight` | 両方が 0.2 を超える | どちらかが 0.1 を下回る |
| `angry` | 無し（Transition がありません） | Expressions Menu でオンにする | Expressions Menu でオフにする |

値は目安です。State に入りにくい場合や、意図せず切り替わってしまう場合は、次の手順で調整します。

1. State Machine のウィンドウの右上にある **Input** で、Web カメラなら **Desktop**、FT の機器なら **VR** を選びます。この後の手順で変える条件の値は、選んだ方だけに使われます。
2. State の間の矢印（Transition）を選びます。右側の **Conditions** に値が出ます。`joy` に入る条件なら、neutral から joy へ向かう矢印です。

![Transition を選んだ State Machine のウィンドウ](images/state-machine-transition.png)

3. 条件の値（[しきい値](#用語集)）を変えます。入りにくければ下げ、意図せず切り替わるなら上げます。
4. 入る条件の値を下げたときは、出る条件の値を、それより低くします。`joy` の出る条件は、joy から neutral へ向かう 2 本の矢印にあります。
5. **Save** を押します。

> **補足:** どのくらいにすればよいか迷ったら、FT Measure で自分の顔を測る方法もあります（「[FT Measure で値の範囲を見る](#ft-measure-で値の範囲を見る)」）。

#### 条件が 2 つ以上あるとき

条件の並べ方によって、切り替わり方が変わります。

- すべて満たしたときに切り替えるには、1 本の Transition に条件を並べます。
- どれか 1 つで切り替えるには、同じ 2 つの State の間に、条件ごとに Transition を作ります。

> **具体例:** テンプレートの `joy` では、入るときは条件をすべて満たす必要があり、出るときはどれか 1 つを満たせば切り替わります。

### Preview で確認する

Preview は、Play Mode に入らずに使います。Play Mode の間は動きません。顔が動くのは Preview の間だけで、アバターは書き換わりません。

1. 設定エディタの **Preview** タブを開き、**Avatar in scene** に、Hierarchy からアバターを入れます。
2. **Device** で、デスクトップの動きを見るなら **Selfie Expression**、VR の動きを見るなら **None** を選びます。前に選んだものが残っていることがあります。
3. **Start preview** を押します。
4. **Inputs** のスライダー（トラッキング値）を動かして、顔と State の変わり方を見ます。
5. **Try expressions** のボタンで、崩れやすい表情を試します。スライダーがまとめて動きます。
6. 見終わったら **Stop preview** を押します。アバターが元に戻ります。

![Preview タブ](images/preview-tab.png)

#### うまくいかないとき: 顔が崩れて見える

2 つ以上の Face movement が、顔の同じ所を同時に強く動かしていると、**Try expressions** の下に、重なりの数が出ます。スライダーの下には、警告が出ます。顔が崩れて見えるときは、警告に付いているボタンで、どれかのシェイプキーを選び直すか、使わないようにします。

### Live input を使って自分の顔で確認する

FT の機器があれば、Preview タブの **Live input** で、自分の顔に合わせてスライダーを動かせます。Web カメラ（Selfie Expression）では使えません。

1. VRChat を閉じます。
2. FT の機器を使える状態にして、VRCFaceTracking を起動します。
3. VRCFaceTracking の **Send Port** を、Live input の **Port** と同じ番号にします。どちらも、既定は 9000 です。
4. （シーンに置いたアバターも動かすときだけ）**Start preview** を押しておきます。押さなくても、スライダーと Face view の顔は動きます。
5. Live input の **Start** を押します。値が届くと、ボタンの下に「受信中」と出て、スライダーが動き始めます。
6. 見終わったら **Stop** を押します。
7. （**Send Port** を変えたときだけ）元の番号に戻します。戻さずに VRChat を起動すると、顔が動かないことがあります。

### Build & Test で確認する

設定を変えたら、「[7. VRChat で試す](#7-vrchat-で試す)」と同じ手順でビルドし、VRChat で確認します。

Transition の条件に合う顔をすると、その State に入り、上書きした Region と **Fixed face movements** の動きに切り替わります。Expressions Menu の State Machine のサブメニューから選んだときも同じです。

## AFK のアニメーション

AFK（VRChat で席を外している状態）の間に再生するアニメーションを選べます。設定エディタの Avatar タブにある **AFK animation (optional)** の枠に、アニメーションのファイル（クリップ）を入れます。

**Fill from Prefab** を押すと、アバターに元からある AFK のクリップが、空いている枠に入ります。**Action Loop** と **FX Loop** が埋まったら、**Save** を押して終わりです。

枠は 6 つあります。

| 枠 | 空のときの動き |
| --- | --- |
| **Action Loop**・**FX Loop** | AFK のアニメーションが作成されません。 |
| **Action Intro**・**Action Outro**・**FX Intro**・**FX Outro** | 始まり（Intro）や終わり（Outro）の部分が再生されません。 |

Loop の 2 つが入っていれば、AFK のアニメーションが作成され、再生するためのトグル（押すたびにオンとオフが切り替わる項目）が Expressions Menu に入ります。AFK のアニメーションが要らなければ、Loop の枠を空にして、**Save** を押します。その後に **Fill from Prefab** を押すと、また埋まることがあります。

## デスクトップ（Selfie Expression）で使う

Selfie Expression は、PC の Web カメラで顔の動きを読み取る VRChat の機能です。VR の機器が無くても、デスクトップのモードで、FTG で作った表情を動かせます。Web カメラの映像は PC の中で処理され、VRChat には送られません。

### Selfie Expression を有効にする

1. VRChat をデスクトップのモードで起動します。
2. Main Menu の **Settings** の **Tracking & IK** を開きます。
3. **Enable Selfie Expression** をオンにします。
4. （カメラが複数あるときだけ）**Current Webcam Device** で、使うものを選びます。

> **うまくいかないとき:** VRChat の動作が重ければ、同じ画面の **Selfie Expression Quality Level** で、読み取りの品質を下げます。

### 動くものと動かないもの

VRChat は、Selfie Expression がどのトラッキング値を送るかを公開していません。作者が 2026-11-16 に FT Measure で測った結果は、次のとおりです。

| 顔の動き | 測った結果 |
| --- | --- |
| まばたき・眉・口の開き・口角・唇 | 表情に合わせて動きました。 |
| 頬を膨らませる | ほとんど動きませんでした。 |
| 舌 | 値が届きませんでした。 |
| 目線 | 値が 0 のままでした。目線は、Avatar Descriptor の Eye Look（目の動きの設定）で動きます。 |

### State に入りにくいとき

値が一定より大きいときに入る State では、条件の値を下げると入りやすくなります。ここでは、笑っても `joy` に切り替わらない場合を例に説明します。テンプレートでは、左右の口角の値がどちらも 0.8 を超えると切り替わりますが、Web カメラではそこまで届かないことがあります。

先に、Web カメラで届く値を FT Measure で測っておくと、範囲を見ながら決められます（「[FT Measure で値の範囲を見る](#ft-measure-で値の範囲を見る)」）。測らなくても、次の手順で調整できます。

1. 設定エディタの **State Machine** のボタンを押します。
2. 開いたウィンドウの右上にある **Input** を、**Desktop** にします。
3. グラフで、neutral から joy へ向かう矢印を押します。
4. 右側の **Conditions** にある 2 つの 0.8 を、0.7 などに少し下げます。
5. （0.6 以下まで下げたときだけ）joy から neutral へ戻る 2 本の矢印の 0.6 も、手順 4 で入れた値より低くします。
6. **Save** を押します。
7. 「[7. VRChat で試す](#7-vrchat-で試す)」と同じ手順で、もう一度試します。

> **うまくいかないとき:** ふつうに話しているだけで `joy` に切り替わるなら、下げすぎです。値を少し上げます。

## VR とデスクトップで分ける

VR の FT の機器とデスクトップの Selfie Expression では、同じ顔をしても、届く値の範囲が違うことがあります。そのため、一部の設定は VR 用とデスクトップ用に分けられます。

分けられるもの:

- Transition（条件に使うトラッキング値と、しきい値）
- 各行の [Curve](#用語集)（トラッキング値に対する動きの大きさ）
- State の **Stop visemes**

VR とデスクトップで共通のもの:

- State の一覧
- Expressions Menu
- 各行の、トラッキング値と Face movement の組み合わせ
- Fixed face movements

### 機器を切り替えて設定する

1. State Machine のウィンドウの右上にある **Input** で、**VR** か **Desktop** を選びます。ツールバーの下の帯に、どちらを編集しているかが出ます。グラフの Transition も切り替わります。

![Input を Desktop にした State Machine のウィンドウ](images/state-machine-desktop.png)

2. Transition を追加したり、条件を変えたりします。選んだ方だけが変わります。

VR とデスクトップで同じ Transition を使っているときに片方を変えると、VR 用とデスクトップ用に分かれます。選んでいない方は、元のままです。

#### Preview で動かす方を選ぶ

Preview が VR とデスクトップのどちらで動くかは、Preview タブの **Device** で決まります。

| Device | 使われる Transition と Curve |
| --- | --- |
| **Selfie Expression**・**Desktop (records)** | デスクトップのもの |
| そのほかの機器と **None** | VR のもの |

> **例外:** **Live input** を使っている間は、**Device** の選択に関係なく VR として動きます。

### FT Measure で値の範囲を見る

FT Measure は、いろいろな表情をしたときの、自分の顔のトラッキング値を測るアプリです。結果を FTG に読み込むと、どの値がどのくらい動くかを見ながら、しきい値を決められます。

読み込んだ記録は参考として表示されるだけで、FTG で作られる設定は変わりません。FT Measure を使わなくても、FTG は使えます。

測り方は、FT Measure のマニュアル（https://github.com/kmnk/ft-measure/blob/master/docs/manual-ja/README.md ）にあります。測り終わったら、次のように読み込みます。

1. 設定エディタの **Devices** タブを開きます。
2. **Add VR recording** か **Add Desktop recording** を押し、記録のファイル（`.jsonl`）を選びます。`avatar.jsonc` と同じ場所の `Measurements/` フォルダにコピーされます。
3. **Save** を押します。記録が設定に登録されます。

![記録が無いときの Devices タブ](images/devices-tab.png)

4. **Recorded faces** の **Face** で、見たい表情を選びます。トラッキング値ごとの範囲が出ます。

![記録を読み込んだ Devices タブ（VR の記録、mouth_smile の表情）](images/devices-recorded.png)

画像は、作者が 2026-11-16 に測った記録です。

列は、左から **真顔**・**真顔で喋る**・**笑顔で喋る**・**Face** で選んだ表情です。最後の列の見出しには、`mouth_smile` のような名前が出ます。真顔のときより大きく動く値ほど上に並び、ほとんど動かないものは薄く表示されます。

> **具体例:** 画像の `MouthCornerPullLeft` は、真顔で喋っている間は 0.57 までで、笑顔（mouth_smile）では 1.00 まで上がっています。`joy` に入るしきい値を 0.57 と 1.00 の間（0.8 など）にすると、真顔で喋っても反応せず、笑うと切り替わります。

5. Preview タブの **Device** で、**VR (records)** か **Desktop (records)** を選びます。記録を読み込むと出てくる項目です。スライダーの下に、測った範囲が表示されます。

![Device を VR (records) にした Preview タブ](images/preview-records.png)

測った範囲の外までスライダーを動かすと、数字と下の文字が黄色になります。**Device** で選んだ機器が送らないトラッキング値では、下の文字がオレンジ色になります。

## State Machine の詳しい設定

### State と Transition を追加する

State Machine のウィンドウのグラフ（State を線でつないだ図）で、次のように操作します。

| すること | 操作 |
| --- | --- |
| State を追加する | 空いた所を右クリックして **Create State** を選びます。 |
| Transition を追加する | 元の State を右クリックして **Make Transition** を選び、行き先を押します。 |
| 最初の State にする | 右クリックして **Set as Default** を選びます。 |
| State を消す | 右クリックして **Delete State** を選びます。 |
| State の位置を変える | ドラッグします。 |
| 拡大・縮小する | マウスホイールを回します。 |
| 全体を表示する | **Frame All** を押します。 |
| 選んだ State を中央に表示する | **F** キーを押します。何も選んでいなければ、全体が表示されます。 |

### Expressions Menu から選べる State

State の **Selectable from menu** にチェックを入れると、Expressions Menu の State Machine のサブメニューにトグルが出ます。トグルがオンの間は、Transition の条件を満たしても、ほかの State に切り替わりません。トグルをオフにすると、最初の State に戻ります。

### Stop visemes

**Stop visemes** にチェックを入れた State では、リップシンク（声に合わせて口を動かす機能）が止まります。舌を出した顔のように、口の形が決まっているときに使います。

使えるのは、アバターの Avatar Descriptor で、Lip Sync が **Viseme Blend Shape** か **Viseme Blend Shape Face Tracking** になっているときだけです。

### Curve

各行の **Curve** は、トラッキング値（横）に対して、Face movement をどのくらい動かすか（縦）を決める曲線です。押すと、Unity の編集用のウィンドウが開きます。曲線の一番高い所が、動く量の最大になります。

#### Curve を変えられる数の上限

Curve を直線から変えた行には、VRChat の Parameter Behavior という機能が使われます。使える数に上限があるので、変えた行が増えたときは **Face tracking cost** を見てください。State Machine のウィンドウで State を選ぶと、右側の一番下に出ます。数の色は、次のことを表します。

| 色 | 意味 |
| --- | --- |
| 赤 | VRChat の上限を超えています。Curve を直線に戻して、数を減らしてください。 |
| 黄色 | パフォーマンスランクが、一番良い [Excellent](#excellent-でなくなる) から下がります。FT はそのまま動きます。 |

### State Machine を追加する

State Machine を 2 つ以上作ると、別々の切り替えを組み合わせられます。

> **具体例:** 表情用の `Emotion` のほかに、頬の色を変える `Cheek` を作り、`blush`（赤らみ）と `pale`（青ざめた顔）を入れておきます。すると、どの表情のときにも頬の色を変えられます。

1. State Machine のウィンドウの左上にある一覧で、**New State Machine…** を選びます。
2. 名前を入れて **OK** を押します。使えるのは、英字・数字・`_` です。
3. グラフの空いた所を右クリックして、State を追加します。
4. 追加した State を選び、**Selectable from menu** にチェックを入れます。Expressions Menu から選べるようになります。
5. 追加した State に入っている間に、動かすものを決めます。やり方は「[State の顔を作る](#state-の顔を作る)」と同じです。
6. **Save** を押します。

> **注意:** 同じ Region を、2 つの State Machine で上書きしないようにしてください。重なっていると、**Check** で指摘が出ます。

## 画面ごとの説明

画面に出ている項目の働きを、名前から調べるための章です。

### FTG のウィンドウ

Unity のメニューバーの **Tools** → **Kmnk** → **Face Tracking Generator** で開きます。

| 項目 | 説明 |
| --- | --- |
| Settings file | 使う設定（`avatar.jsonc`）を選びます。プロジェクトごとに記憶され、次に開いたときも同じものが選ばれます。 |
| Avatar name | **Create** で作る設定の名前を入れます。プロジェクトごとに記憶されます。 |
| Manual | このマニュアルを開きます。 |
| Help | 画面の説明を、日本語・英語・非表示から選びます。 |
| Create | テンプレートから新しい設定を作ります。`Assets/Kmnk/FaceTrackingGenerator/Settings/<名前>/` に、2 つのファイルができます。 |
| Create from Folder… | 設定エディタの **Share** で書き出したフォルダを選び、その中の表情の設定をもとに、新しい設定を作ります。 |
| Open Settings Editor | 設定エディタを開きます。 |
| Check | 保存した設定に問題が無いかを調べます。下の **Generate** で書き出した FX のコントローラーがあれば、一緒に調べます。 |
| Avatar in scene | 設定のコンポーネントを付けるアバターを入れます。 |
| Add Settings Component | 選んだアバターに、設定のコンポーネントを付けます。 |
| Advanced: Generate files, Scenario check | 開くと、次の 2 つが出ます。 |
| Generate（Advanced） | 生成されたコントローラーと Prefab Variant（アバターのプレハブをもとにした派生のファイル）を、`Assets/FaceTrackingGeneratorOutput/<名前>/` に書き出します。元のアバターは書き換えません。 |
| Scenario check (Play Mode)（Advanced） | FTG を開発するときの確認に使います。普段は必要ありません。 |

FTG を開発する人は、**Scenario check** を使えます。顔の動かし方を書いたファイル（シナリオ）を **scenario .txt** で選び、**Run scenario on the generated prefab** を押します。書かれたとおりに顔が動き、結果が記録されます。

### 設定エディタ

Unity のメニューバーの **Tools** → **Kmnk** → **Face Tracking Settings Editor** で開きます。タイトルは **FT Settings Editor** です。

- 一番上の行: **Settings file**・**Reload**・**Save**・**Share**
- その下の行: **Face view** と **State Machine** のボタン

| 項目 | 説明 |
| --- | --- |
| Reload | ファイルから設定を読み直します。 |
| Discard | 保存していない変更を捨てます。保存せずに **Reload** を押したときや、別の設定を開こうとしたときの、確認のウィンドウに出ます。 |
| Save | 設定を保存します。ファイルに書いた `//` のコメントは消えます。 |
| Unsaved changes | 保存していない変更があることを知らせます。State Machine のウィンドウにも出ます。 |
| Share | 表情の設定を、フォルダに書き出したり（**Export expression…**）、フォルダから読み込んだり（**Import expression…**）します。 |
| Resume | VRChat SDK のビルドに失敗して、ウィンドウが止まったままのときに押します。また操作できるようになります。 |

**Share** の対象は、表情の設定だけです。読み込んでも、アバターの設定は上書きされません。保存していない変更があると使えないので、先に **Save** を押します。

#### Avatar タブ

| 項目 | 説明 |
| --- | --- |
| Prefab | 設定を付けるアバターのプレハブ（`.prefab` のファイル）を入れます。Hierarchy からドラッグすると、元になっているプレハブが入ります。 |
| Fill from Prefab | プレハブの中身から、設定を自動で埋めます（下の「Fill from Prefab で埋まるもの」）。 |
| Face mesh | 顔のメッシュ（形のデータが入っている部品）を選びます。 |
| Face movements | 一覧の見出しです。右に、選んだ数と *Not set* の数が出ます。 |
| Movement | Face movement の名前が並ぶ列です。 |
| Blendshape / Property | 使うシェイプキーか、マテリアルのプロパティを選ぶ列です。 |
| Menu | FT と AFK のトグルを入れる Expressions Menu を選びます（下の「うまくいかないとき: Expressions Menu にトグルが入らない」）。 |
| FT toggle name / AFK toggle name | Expressions Menu に出る、FT と AFK のトグルの名前を決めます。 |
| Submenu name (optional) | トグルと State Machine の項目をまとめる、サブメニューの名前を決めます。テンプレートでは `Face Tracking` です。空にすると、元からある項目と同じ階層に並びます。 |
| AFK animation (optional) | AFK の間に再生するクリップを入れます（「[AFK のアニメーション](#afk-のアニメーション)」）。 |
| Not set | シェイプキーをまだ選んでいないことを表します。 |
| (not in mesh) / (not in materials) | 選んだものがアバターに見つからないときに、赤く出ます。選び直してください。 |
| 行の下の「〜 で動く」 | その行を動かすトラッキング値を表します。決まった State の間だけ動く場合は、「（Emotion が joy のとき）」のように付きます。 |
| 行の下の「固定」 | State の **Fixed face movements** で使っていることを表します。 |
| Perfect Sync | テンプレートの neutral に最初から入っている、パーフェクトシンクの動きに付きます。 |
| unused | どの State でも使っていないことを表します。 |
| Scale | このアバターで動かす量を弱めるための値（0〜1）を入れます。 |
| + Add Face Movement | Face movement を追加します。開いたウィンドウ（**New face movement**）の **Name** に `Region.名前` の形で入力し、**Add** を押します。やめるときは **Cancel** を押します。 |
| ゴミ箱 / Del | どの State でも使っていない Face movement を消します。ゴミ箱の絵を表示できないときは Del と出ます。 |
| Rename… | Face movement の名前を、表情の設定とアバターの設定の両方で変えます。開いたウィンドウ（**Rename face movement**）に新しい名前を入れ、**Rename** を押します。 |
| Layers | アバターに元からあるレイヤーが並びます。上の欄で、見るコントローラー（**FX**・**Gesture**・**Action**）を選びます。 |
| Stop while FT | FT が動いている間、そのレイヤーで新しい表情に切り替わらないようにします。 |
| Mute while FT | FT が動いている間、そのレイヤーを丸ごと止めます。**FX** でだけ選べます。 |
| Remove | FT の設定を組み込むときに、そのレイヤーを取り除きます。元のコントローラーのファイルは変わりません。 |

> **例外:** プレハブとのつながりを外した（Unpack した）アバターと、FBX などのモデルのファイルを直接シーンに置いたアバターは、**Prefab** に入れられません。元の `.prefab` があれば、Project ウィンドウからドラッグしてください。

##### Fill from Prefab で埋まるもの

- 顔のメッシュと Expressions Menu: 見つかったものが入ります。シェイプキーと違い、自分で選んだものも入れ替わります。
- *Not set* の Face movement: 名前の最後の部分（`eyeBlinkLeft` など）と同じ名前のシェイプキーが入ります。
- *Not set* のまばたき・口角・`joy` の目: 多くのアバターで使われている名前（`vrc.blink_left`・`まばたき`・`笑い` など）でも探します。
- AFK のアニメーションの空いている枠: アバターに元からある AFK のクリップが入ります。

##### うまくいかないとき: Expressions Menu にトグルが入らない

- アバターに Expressions Menu が無いと、トグルも State Machine のサブメニューも入りません。**Check** で指摘が出ます。
- 項目がいっぱいのときも、入らないことがあります。Unity の Console（お知らせやエラーが出るウィンドウ）に、`notice: menu:` を含む文が出ます。**Menu** で、空きのあるサブメニューを選んでください。
- **Menu** には、アバターの Expressions Menu か、そのサブメニューを選びます。選んだ所にトグルなどが入ります。空のときと、アバターのメニューに無いものを選んだときは、一番上の階層に入ります。

##### Region の変更と Perfect Sync の印の決まり

- neutral などの State の行で使っている Face movement は、名前のうち、最初の `.` より前（Region）を変えられません。
- **Perfect Sync** の印は、neutral から外した動きには付きません。

#### Preview タブ

| 項目 | 説明 |
| --- | --- |
| Avatar in scene | 顔の動きを試すアバターを、Hierarchy からドラッグして入れます。 |
| Start preview / Stop preview | シーンのアバターで顔の動きを試します。止めると元に戻ります。 |
| Device | スライダーの下に、どの機器の値の範囲を出すかを選びます。**None** では出ません。Preview が VR とデスクトップのどちらとして動くかも、ここで決まります（「[機器を切り替えて設定する](#機器を切り替えて設定する)」）。 |
| Menu | Expressions Menu で State を選んだときの顔を表示します。 |
| Inputs | トラッキング値のスライダーが並びます。 |
| まだ使っている表情が無い値 | 選んだ機器が送るトラッキング値のうち、顔の動きにも Transition の条件にも使っていないものです。**Device** で機器を選ぶと出ます。 |
| Reset | スライダーを 0 に戻します。 |
| Try expressions | スライダーをまとめて動かし、崩れやすい表情を試します。 |
| 重なり | 顔の同じ所を動かしている Face movement の、重なりの数を表します。 |
| 〜 を選び直す / 〜 を使わない | 重なりの警告に付くボタンです。シェイプキーを選び直すか、*Not set* に戻します。 |
| Weights | 各シェイプキーがどのくらい動いているかを一覧で表示します。 |
| Amount / Source | Weights の列です。動いている量と、動かしているもの（トラッキング値か、State の **Fixed face movements**）が出ます。 |
| Live input（Start / Stop） | VRCFaceTracking から届いた値でスライダーを動かします。**Port** には、受け取るポートの番号を入れます。 |

**Try expressions** に出るのは、次のうち、表情の設定で使っている動きに合うものだけです: **ふつうの顔**・**笑って目を閉じる**・**口を開けて笑う**・**口を大きく開ける**・**目を見開く**・**横を見る**。**Help** で日本語を選んでいないときは、英語で表示されます。

#### Devices タブ

| 項目 | 説明 |
| --- | --- |
| Recordings | 読み込んだ記録が並びます。まだ無いときは、読み込むと何が分かるかの説明が出ます。 |
| Add VR recording / Add Desktop recording | FT Measure の記録を `Measurements/` フォルダにコピーします。**Save** を押すと、設定に登録されます。 |
| × | 記録を設定から外します。**Save** を押すと、`Measurements/` フォルダからも消えます。 |
| Recorded faces | 測った表情ごとに、トラッキング値の範囲を表示します。 |
| Face | 見たい表情を選びます。 |
| VR / Desktop | どちらの記録を見るかを選びます。State Machine のウィンドウの **Input** も一緒に切り替わります。 |

### State Machine のウィンドウ

Unity のメニューバーの **Tools** → **Kmnk** → **Face Tracking State Machine** で開きます。タイトルは **FT State Machine** です。

| 項目 | 説明 |
| --- | --- |
| 左上の一覧 | 表示する State Machine を選びます。追加（**New State Machine…**）・名前の変更（**Rename "<名前>"…**）・削除（**Delete "<名前>"…**）も、ここから行います。 |
| New state machine / Rename state machine | State Machine に名前を付けるウィンドウです。**OK** を押すと決まります。 |
| Save | 設定を保存します。保存していない変更があるときに出ます。 |
| × | 行や条件を消します。 |
| + State Machine | State Machine を作成します。1 つも無いときに出ます。 |
| + State | State を追加します。グラフの空いた所を右クリックして **Create State** を選んでも追加できます。 |
| Input | **VR** と **Desktop** のどちらの設定を変えるかを選びます。 |
| Frame All | グラフ全体を表示します。 |
| **F** キー | 選んだ State を中央に表示します。何も選んでいなければ、全体を表示します。 |
| 緑の Menu の箱 | Expressions Menu を表します。点線の先が、そこから選べる State です。 |
| State | 選んだ State の名前です。ここで書き換えられます。最初の State には **(default)** と付きます。 |
| Selectable from menu | チェックを入れると、Expressions Menu からも選べるようになります。 |
| Stop visemes | チェックを入れると、その State の間は、リップシンクが止まります。 |
| Regions | Region ごとの設定が並びます。 |
| Neutral / Override / Off | 普段の顔（neutral）と同じように動かすか、下の行で上書きするか、止めるかを選びます。 |
| + Add Row | **Override** にした Region に行を追加します。追加できるトラッキング値が無いときは **(every key is written)** と出ます。 |
| Add Key・Remove Key | トラッキング値を追加・削除します。最初の State を選び、Region の見出しを右クリックすると出ます。 |
| Don't move | その行のトラッキング値では、何も動かさないようにします。 |
| Copy from / Copy | **Copy from** で選んだ State から、同じ Region の行をコピーします。選べるのは、その Region を **Override** にしている State です。 |
| Key / Movement / Curve | 行に並ぶ欄です。左から、トラッキング値、動かす Face movement、Curve です。 |
| New face movement… | Face movement を追加するウィンドウを開きます。**Movement** の選択肢と、**Fixed face movements** の **+ Add Face Movement** のメニューにあります。 |
| Curve | トラッキング値に対する動きの大きさを決めます（「[Curve](#curve)」）。 |
| Fixed face movements | State の間ずっと出しておく Face movement と、その量（0〜100）を決めます。 |
| Make Transition / Set as Default / Delete State | State を右クリックすると出る項目です。順に、Transition を追加する、最初の State にする、State を消すための項目です。 |
| Duration | 選んだ Transition で、切り替わりにかかる秒数を決めます。 |
| Transition | 選んだ Transition の、元と行き先の State を表示します。 |
| Conditions | 選んだ Transition の条件が並びます。**+ Add Condition** で追加します。 |
| Remove Transition | 選んだ Transition を消します。 |
| Face tracking cost | 設定から生成されるもの（下の表の 3 つ）の数と、パフォーマンスランクを表示します。State を選ぶと、右側の一番下に出ます。 |
| Open Settings Editor | 設定エディタを開きます。使う設定がまだ開かれていないときに出ます。 |

**Face tracking cost** に出る数の上限は、次のとおりです。

| 項目 | 上限 |
| --- | --- |
| Parameter Behaviors | 128（VRChat の上限） |
| Expression instructions | 2048（VRChat の上限） |
| Face Tracking Operations | 2000（超えると、パフォーマンスランクが [Excellent](#excellent-でなくなる) から下がる） |

### Face view

Unity のメニューバーの **Tools** → **Kmnk** → **Face Tracking Face View** か、設定エディタの **Face view** のボタンで開きます。タイトルは **FT Face View** です。シーンとは別に、プレハブの顔を表示します。

| 場面 | 表示される顔 |
| --- | --- |
| シェイプキーの一覧でマウスを重ねている間 | そのシェイプキーを 100 にした顔 |
| Preview を動かしている間 | Preview と同じ顔 |
| State を選んだとき | その State の顔 |

表示は、次の操作で変えられます。

| すること | 操作 |
| --- | --- |
| 顔を回す | ドラッグします。 |
| 見る高さを変える | **Height** を動かします。 |
| 向きを戻す | **Reset view** を押します。 |

### Settings Component

**Add Settings Component** でアバターに付く、設定のコンポーネントです。Inspector には **Face Tracking Generator Settings** と出ます。使っている設定のファイルが表示され、設定エディタで開くこともできます。右上の **?** を押すと、このマニュアルの GitHub のページが開きます。

## 用語集

| 言葉 | 意味 |
| --- | --- |
| トラッキング値 | VRChat が受け取る、顔の各部分の動きの量（0〜1）です。`EyeClosedLeft`・`JawOpen` などの名前があり、画面では **Key** の列に出ます。 |
| Face movement | 「左目のまばたき」のような顔の動き 1 つ 1 つに、「Region.名前」の形（`eye.eyeBlinkLeft` など）で名前を付けたものです。どのシェイプキーを使うかは、アバターの設定で選びます。 |
| Region | 顔を目（eye）・唇（lip）などに分けた、それぞれの部分です。State では、この単位で動き方を上書きできます。 |
| neutral | 最初の State です。ほかの State に入っていないときの、普段の顔に当たります。 |
| State | `joy` などの、切り替えて使う顔の状態です。Region の上書きと **Fixed face movements** を設定できます。 |
| State Machine | State と Transition をまとめたものです。複数作って、同時に使えます。 |
| Transition | 別の State への切り替えです。どのトラッキング値がいくつになったら切り替えるかを決めます。 |
| しきい値 | Transition の条件で、トラッキング値と比べる値です。 |
| Curve | トラッキング値に対して、Face movement をどのくらい動かすかを決める曲線です。一番高い所が、動く量の最大（0〜1）になります。 |
| Scale | 動かす量を、アバターごとに弱めるための値です。 |
| Blendshapes Set | VRChat が標準で備えている FT の機能で使う、シェイプキーの組です。FTG では、Region と State ごとに生成されます。 |
| Forward to Animator | トラッキング値を Animator のパラメータに渡す、VRChat の機能です。FTG では、Transition の条件に使うものだけを渡します。 |
| Forwarded Parameters | Forward to Animator で渡すパラメータの数です。10 を超えると、パフォーマンスランクが Excellent から下がります。 |
| Excellent | VRChat のパフォーマンスランク（アバターの重さの評価）で、一番良いランクです。 |
| シェイプキー | アバターの顔などの形を変える仕組みです。Unity と FTG の画面では Blendshape と出ます。 |
| プレハブ | アバターなどをまとめたファイル（`.prefab`）です。 |
| Hierarchy | シーンに置いたものの一覧が出る、Unity のウィンドウです。 |
| Project | プロジェクトのファイルの一覧が出る、Unity のウィンドウです。 |
| Inspector | 選んだものの中身が出る、Unity のウィンドウです。 |
| Expressions Menu | VRChat の中で開く、アバターの表情や機能を切り替えるメニューです。 |

## 動作環境

- Unity 2022.3（VRChat の推奨バージョン）
- VRChat SDK - Avatars 3.10.6 以上
- NDMF 1.14.7 以上 2.0.0 未満（FTG と一緒に入ります）
- PC 版の VRChat（Android（Quest）版で動くかどうかは確認していません）

顔の動きを読み取る機器:

- デスクトップで使うとき: Web カメラ。VRChat の Selfie Expression で読み取ります。有料プラン VRC+ は必要ありません。
- VR で使うとき: FT の機器と VRCFaceTracking。Steam 版の 2026-11-02 の更新「Avalonia Update」以降のバージョンが必要です。Steam 版は自動で更新されます。

## 入れ方

FTG は、VRChat 用のパッケージの形式（VPM）で配布しています。VCC か ALCOM で入れてください。画像つきの説明は「[1. FTG を入れる](#1-ftg-を入れる)」にあります。

1. NDMF のリポジトリを追加します: `https://vpm.nadena.dev/vpm.json`
2. FTG のリポジトリを追加します: `https://kmnk.github.io/vpm-repos/index.json`
3. Unity でプロジェクトを開いていたら、閉じます。
4. パッケージの一覧で **Face Tracking Generator** を追加します。
5. Unity でプロジェクトを開き、メニューバーの **Tools** → **Kmnk** → **Face Tracking Generator** を押します。

![FTG のウィンドウ](images/generator-window.png)

> **うまくいかないとき:** FTG のリポジトリを追加できなければ、「[付録: zip から入れる](#付録-zip-から入れる)」を見てください。

NDMF のリポジトリを追加すると、Modular Avatar（アバターを改変するための別のツール）も一覧に出ますが、FTG には必要ありません。Modular Avatar が既に入っているプロジェクトでも、FTG は使えます。

## 更新と削除

### 更新のしかた

1. Unity でプロジェクトを開いていたら、閉じます。
2. VCC か ALCOM のパッケージの一覧で、新しいバージョンを選びます。

**Create** で作成された設定（`Assets/Kmnk/FaceTrackingGenerator/Settings/`）は、更新しても残ります。

> **注意:** `Packages/dev.kmnk.face-tracking-generator/` の中に、自分のファイルを置かないでください。更新すると消えます。

### 消し方

1. Hierarchy でアバターを選びます。
2. Inspector の **Face Tracking Generator Settings** の名前を右クリックして、**Remove Component** を選びます。
3. Unity のメニューバーの **File** → **Save** で、シーンを保存します。
4. Unity でプロジェクトを閉じます。
5. パッケージの一覧から Face Tracking Generator を外します。
6. （要らないときだけ）次のフォルダも消します。
   - `Assets/FaceTrackingGeneratorOutput/`: 生成されたもの
   - `Assets/Kmnk/FaceTrackingGenerator/Settings/`: 自分で作った設定。もう一度使うつもりなら残します

## 困ったとき

### 顔が動かない

「はじめての FT」の手順を終えても動かないときは、上から順に確認してください。

1. 着ているのは、**SDK Test Avatars** にあるアバターですか。前にアップロードしたものは、もう一度アップロードするまで変わりません。
2. Expressions Menu で、**Face Tracking** の中の **FaceTrack** はオンになっていますか。
3. （デスクトップで試すときだけ）Main Menu の **Settings** → **Tracking & IK** で、**Enable Selfie Expression** がオンになっていますか。使う Web カメラが選ばれていますか。
4. （VR で試すときだけ）VRCFaceTracking は起動していますか。
5. Unity の Hierarchy でアバターを選ぶと、Inspector に **Face Tracking Generator Settings** が出ますか。出なければ「[6. アバターに設定を付ける](#6-アバターに設定を付ける)」に戻ります。
6. 設定エディタの Avatar タブで、まばたきと口の開きのシェイプキーを選び、**Save** を押しましたか。*Not set* のままなら「[4. まばたきと口の開きを確かめる](#4-まばたきと口の開きを確かめる)」に戻ります。

Unity で直した後は、もう一度 **Build & Test** を押し、新しくできたアバターに着替えます。

顔を動かしても表情が変わらなければ、カメラや機器の側も確認してください。顔の動きが届いていない間、アバターは FT を使わないときの表情に戻ります。

それでも動かないときは、次の表を見てください。

| 状況 | 理由と直し方 |
| --- | --- |
| 笑ったときなどに、目が閉じなくなる | `eye.joy`・`eye.angry`・`eye.sad` のまばたき（`eyeBlinkLeft`・`eyeBlinkRight`）が、*Not set* かもしれません。設定エディタの Avatar タブで **Fill from Prefab** を押し、続けて **Save** を押してください。 |
| 口だけが動かない | 声を出している間、口は FT ではなく声に合わせて動きます。声を出さずに口を動かしても反応しないときは、マイクに周りの音が入っていないかを確認してください。 |
| VRCFaceTracking が古い | Steam 版の 2026-11-02 の更新「Avalonia Update」より前のバージョンは、値の送り方が違うため、FTG の設定では顔が動きません。更新してください。 |
| 別の FT の設定が既にある（**Check** で指摘が出ます） | Avatar Descriptor の Face Tracking に、顔を動かす設定が既にあると、そちらが残り、FTG の設定は書き込まれません。FTG のものを使うには、下の手順で上書きしてください。 |

#### 既にある FT の設定を、FTG のもので上書きする

1. アバターのプロジェクトのフォルダにある `Assets/Kmnk/FaceTrackingGenerator/Settings/<名前>/avatar.jsonc` を、メモ帳などで開きます。
2. `"overwriteFaceTracking": false` の `false` を、`true` に書き換えて保存します。
3. 設定エディタの **Reload** を押します。

### 笑って目を閉じても笑顔の目にならない

1. 設定エディタの Avatar タブで、`eye.joy.eyeBlinkLeft`・`eye.joy.eyeBlinkRight` の右の欄を見ます。普段のまばたきと同じものが入っていれば、笑顔の目に選び直し、**Save** を押します。
2. Preview タブで **Start preview** を押し、「笑って目を閉じる」で笑顔の目になるかを見ます。
3. Preview では笑顔の目になるのに、VRChat の中では普段のまばたきのままなら、笑ったときの口角の値が、`joy` に入る条件に届いていない可能性があります。「[State に入りにくいとき](#state-に入りにくいとき)」の手順で、条件の値を下げます。

> **例外:** 笑顔の目になるシェイプキーが無いアバターでは、笑っていても、普段のまばたきと同じ閉じ方になります。

### Check で指摘が出た

指摘の中には、英語で出るものや、直さなくてよいものもあります。

| 指摘 | 対処 |
| --- | --- |
| `layer 'Left Hand' is not in FX`（`Right Hand` も同じ） | 直さなくても、FT の設定は組み込まれます。そのまま次の手順へ進んでください。 |
| `left/right:` で始まり `has no right side` で終わる | 左の行にしかシェイプキーが入っていません。右の行でも選んでください。 |
| 「Face Tracking に、既に設定があります。」 | 「[顔が動かない](#顔が動かない)」の「別の FT の設定が既にある」を見てください。 |

設定エディタで直したら、**Save** を押してから、もう一度 **Check** を押します。

表に無い指摘が出たときは、文の中にある名前（`eye.eyeBlinkLeft` など）を手がかりに、設定エディタの行を見直してください。分からなければ、指摘の文を添えて「[問い合わせ](#問い合わせ)」の連絡先に知らせてください。

> **補足:** `Left Hand` の指摘は、設定エディタの Avatar タブの **Layers** で、同じ名前の行の **Stop while FT** を外すと消えます。

### まばたきが重なる

アバターに、自動でまばたきするレイヤーが元から入っていると、FT によるまばたきと重なります。設定エディタの Avatar タブの **Layers** で、そのレイヤーの **Mute while FT** にチェックを入れ、**Save** を押してください。

> **例外:** Avatar Descriptor の Eye Look で設定したまばたきは、neutral で `EyeClosedLeft` か `EyeClosedRight` を使っていれば重なりません。Eyelids Type が、自動で Face Tracking に変わるためです。

### Excellent でなくなる

Excellent は、VRChat のパフォーマンスランク（アバターの重さの評価）で、一番良いランクです。下がっても、FT は動きます。

| 原因 | 対処 |
| --- | --- |
| Transition の条件に使うトラッキング値の数が 10 を超えた（[Forwarded Parameters](#用語集)） | 条件に使うトラッキング値の種類を減らしてください。 |
| VR とデスクトップで Curve を分けた | State Machine のウィンドウの **Face tracking cost** で、Face Tracking Operations を見てください。2000 を超えていれば、分けた行の Curve をすべて、VR とデスクトップで同じ形に戻してください。 |

1 行でも Curve を分けると、Blendshapes Set の数が 2 倍になり、Face Tracking Operations も増えます。

### 目線が動かない

目のボーン（目を回すための骨組み）で目線を動かすアバターでは、目線が FT に反応しないことがあります。次の手順で設定を書き換えてください。Web カメラでは目線の値が届かないので、書き換えても、自分の目には合わせて動きません（「[動くものと動かないもの](#動くものと動かないもの)」）。

1. アバターのプロジェクトのフォルダにある `Assets/Kmnk/FaceTrackingGenerator/Settings/<名前>/avatar.jsonc` を、メモ帳などで開きます。
2. `"eyeGazeMode"` の `"FaceTracking"` を、次のどちらかに書き換えて保存します。
   - `"Both"`: シェイプキーとボーンの両方で目線を動かします。
   - `"BoneRotation"`: ボーンだけで目線を動かします。
3. 設定エディタの **Reload** を押します。

### ウィンドウが止まったまま

VRChat SDK がビルドしている間は、設定エディタ・Face view・State Machine のウィンドウが止まります。ビルドに失敗した後も止まったままなら、**Resume** を押してください。

### NDMF の Manual Bake で FT の設定が組み込まれない

NDMF の Manual Bake（アップロードせずに、変換後のアバターを Unity の中に作る機能）を使うと、FTG はエラーで止まります。FT は、Play Mode かアップロードで確認してください。

### Live input の後に VRChat で顔が動かない

Live input のために VRCFaceTracking の **Send Port** を変えたときは、元の番号に戻してから VRChat を起動してください。

## 問い合わせとライセンス

### 問い合わせ

不具合の報告と問い合わせは、BOOTH のメッセージか、GitHub の Issues（https://github.com/kmnk/VRChat_FaceTrackingGenerator/issues ）で受け付けています。返事ができないこともあります。

次のことには対応していません。

- 作者が代わりに、アバターごとの設定を作ったり、シェイプキーを選んだりすること
- 表情を改変するほかのツールと組み合わせたときの動作
- VRCFaceTracking と FT の機器の設定
- 「Avalonia Update」（2026-11-02）より前の VRCFaceTracking での動作
- Unity 2022.3 以外での動作
- Android 版の VRChat での動作

### ライセンスと無保証

FTG は MIT ライセンスです（パッケージの `LICENSE.txt`）。無保証で配布しているので、使ったことで損害が生じても、作者は責任を負いません。使うかどうかは、ご自身の判断と責任でお願いします。

## 付録: zip から入れる

VCC や ALCOM に FTG のリポジトリを追加できないときは、zip のファイルからも入れられます。

1. NDMF のリポジトリ（`https://vpm.nadena.dev/vpm.json`）を、VCC か ALCOM に追加しておきます。
2. GitHub の Releases（https://github.com/kmnk/VRChat_FaceTrackingGenerator/releases ）から、`dev.kmnk.face-tracking-generator-<バージョン>.zip` をダウンロードします。
3. zip を、消さずに置いておけるフォルダに展開します。開いてすぐの所に `package.json` があれば、正しく展開できています。
4. VCC の **Settings** の **Packages** にある **User Packages** の **Add** で、展開したフォルダを選びます。
5. アバターのプロジェクトの **Manage Project** で **Face Tracking Generator** を追加します。

更新するときは、新しい zip を展開し、**User Packages** に登録したフォルダと入れ替えます。この入れ方では、新しいバージョンが出ても、一覧からは更新できません。

消し方は、VCC で入れたときと同じです（「[消し方](#消し方)」）。
