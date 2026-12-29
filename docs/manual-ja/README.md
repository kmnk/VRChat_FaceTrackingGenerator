# Face Tracking Generator マニュアル

Face Tracking Generator（FTG）は、VRChat のアバター用に、フェイストラッキング（FT）の設定を作るツールです。フェイストラッキングは、自分の顔の動きに合わせて、アバターの顔を動かす仕組みです。

FTG は Unity の中で使います。VRChat をデスクトップで使う場合は、Web カメラでアバターの顔を動かせます。VR 用の FT の機器は無くてもかまいません。

## はじめての FT（顔を動かすまで）

この章の手順を上から順に進めると、VRChat の中で、アバターの目と口が自分の顔に合わせて動くようになります。`^ ^` の形の目が用意されているアバターなら、笑いながら目を閉じたときに、アバターの目を `^ ^` の形にすることもできます。

必要なもの:

- VRChat にアップロードしたことのあるアバターの、Unity のプロジェクト（VRChat Creator Companion（VCC）か ALCOM で作ったもの）
- VRChat SDK - Avatars 3.10.6 以上（手順 1 で確認します）
- PC 版の VRChat
- 顔の動きを読み取る機器（次のどちらか）
  - デスクトップで試すとき: Web カメラ（カメラで顔を動かす機能は、VRChat の有料プラン VRC+ に入っていなくても使えます）
  - VR で試すとき: VR 用の FT の機器と、PC のアプリ VRCFaceTracking（機器が読み取った顔の動きを VRChat に送るアプリ。Steam で配布されています）

FTG と、FTG を動かすのに必要な NDMF というツールは、手順 1 で入れます。対応するバージョンなどの詳しい条件は「[動作環境](#動作環境)」にあります。

### 1. FTG を入れる

VCC か ALCOM で、アバターのプロジェクトに FTG を入れます。NDMF も一緒に入ります。ここでは、VCC の画面で説明します。

まず、リポジトリ（FTG などのパッケージの配布元）を 2 つ追加します。

- 1 つ目（NDMF）: `https://vpm.nadena.dev/vpm.json`
- 2 つ目（FTG）: `https://kmnk.github.io/vpm-repos/index.json`

画像の赤い枠に付いている番号は、手順に書いた ①、② などの番号と対応しています。この後の画像でも同じです。

1. VCC の **Settings** の画面を開き、画面の上の方にある ① **Packages** を押します。
2. ② **Add Repository** を押します。
3. 出てきた ③ **Repository Listing URL** の欄に、1 つ目の URL を入れます。
4. ④ **Add** を押します。
5. 確認の画面が出たら、**I Understand, Add Repository** を押します。**Installed Repositories** の一覧に、追加したリポジトリが出ます。
6. 2 つ目の URL も、② から同じ手順で追加します。

![VCC の Settings にある Packages の画面（リポジトリを追加するところ）](images/first-vcc.png)

画像は、2 つ目の URL を入力して、これから **Add** を押すところです（VCC 2.4.5）。

次に、プロジェクトに FTG を入れます。

1. Unity でプロジェクトを開いている場合は閉じます。
2. VCC のプロジェクトの一覧（**Projects**）で、アバターのプロジェクトの **Manage Project** を押します。パッケージの一覧が出ます。
3. **VRChat SDK - Avatars** の行のバージョンを確認します。3.10.6 より古ければ、その行で新しいバージョンを選んで更新します。
4. **Face Tracking Generator** の行の右の **+** を押します。
5. Unity でプロジェクトを開きます。メニューバーの **Tools** の中に **Kmnk** があれば、FTG が入っています。

リポジトリを追加できないときは「[付録: zip から入れる](#付録-zip-から入れる)」を見てください。

### 2. FT の設定を作る

1. Unity のメニューバーの **Tools** → **Kmnk** → **Face Tracking Generator** を押します。FTG のウィンドウが開きます。
2. ウィンドウの説明が英語なら、右上の **Help** で **日本語** を選びます。この後の手順では、日本語を選んだときの画面で説明します。
3. ① **Avatar name** に、設定の名前（アバターの名前など）を入れます。
4. ② **Create** を押します。**Settings file** に `avatar` と出れば、設定が作成されています。

![設定を作るときの FTG のウィンドウ](images/first-create.png)

### 3. アバターを入れて、設定を自動で埋める

シェイプキーは、アバターの顔などの形を変える仕組みです。まばたき・口の開き・笑った目などが、それぞれ 1 つのシェイプキーになっています。FTG は、よく使われている名前のシェイプキーをアバターから探して、自動で設定に入れます。

1. アップロードのときに使ったシーン（アバターを置いた Unity のファイル）を開きます。Hierarchy（シーンに置いたものの一覧が出るウィンドウ）に、アバターの名前があることを確認します。
2. FTG のウィンドウの「2. 設定を編集する」にある **Open Settings Editor** を押します。設定エディタが開きます。この後の操作は、設定エディタの **Avatar** タブで行います。
3. Hierarchy にあるアバターを、設定エディタの ① **Prefab** の欄へドラッグします。すると、そのアバターの元になっているファイル（`.prefab`）が欄に入ります。
4. ② **Fill from Prefab** を押します。**Face mesh** の欄に顔の部品の名前が入り、その下の一覧には、見つかったシェイプキーの名前が入ります。

![設定エディタの Prefab と Fill from Prefab](images/first-prefab.png)

画像では、アバターの名前と顔の部品の名前を灰色で隠しています。この後の画像でも同じです。

**Prefab** の欄の下に「Prefab に入れられませんでした。」と出たときは、アバターの `.prefab` のファイルを自分で入れます。

1. Project ウィンドウ（プロジェクトのファイルの一覧が出るウィンドウ）で、アバターを Hierarchy に置いたときに使った `.prefab` のファイルを探します。
2. そのファイルを、① **Prefab** の欄へドラッグします。その後は、上の手順の ② **Fill from Prefab** から続けます。

### 4. まばたきと口の開きを確かめる

設定エディタの一覧（**Face movements**）で、まばたきと口の開きにシェイプキーが入っているかを確認します。一覧の左側には顔の動きの名前が、右側の欄にはその動きに使うシェイプキーの名前が出ます。

1. 設定エディタの左上の **Face view** のボタンを押します。アバターの顔だけを映すウィンドウが開くので、設定エディタと並べておきます。
2. 一覧を下へたどり、① まばたき（`eye.eyeBlinkLeft`・`eye.eyeBlinkRight`）と ② 口の開き（`jaw.jawOpen`）の右の欄を見ます。*Not set* と出ている欄は、使うシェイプキーがまだ選ばれていません。

![まばたきと口の開きの行](images/first-parts.png)

画像のアバターでは、まばたきのシェイプキーは自動で入り、口の開きは *Not set* のままです。まばたきのシェイプキーの名前は、灰色で隠しています。

① と ② のほかの行は、*Not set* のままでかまいません。*Not set* はエラーではなく、その動きを使わないという意味です。行の下の小さな文字と、青い **Perfect Sync** の印も、この章では気にしなくてかまいません。

**① か ② に *Not set* の行があれば**、次の手順でシェイプキーを選びます。① と ② のどの行にもシェイプキーが入っていれば、この下の「笑って目を閉じたときのシェイプキーを確認する」へ進みます。

1. *Not set* の欄を押します。シェイプキーの一覧が開きます。
2. 一覧にあるシェイプキーにマウスを重ねると、そのシェイプキーを動かした顔が Face view に出ます。一覧の上にある入力欄に文字を入れると、名前で絞り込めます。
3. Face view の顔を見ながら、行に合うシェイプキーを選びます。`eye.eyeBlinkLeft` には左目を閉じるもの、`eye.eyeBlinkRight` には右目を閉じるもの、`jaw.jawOpen` には口を開けるものを選びます。左右はアバターから見た向きなので、左目は画面の右側に見えます。
4. まばたきのシェイプキーを選んだときは、**Fill from Prefab** をもう一度押します。笑った顔・怒った顔・悲しい顔のときのまばたきの行にも、同じシェイプキーが入ります。押さないままだと、笑っている間などは、自分が目を閉じてもアバターの目が閉じません。もう一度押しても、自分で選んだシェイプキーはそのまま残ります。

片目ずつ閉じるシェイプキーが無いアバターでは、左目と右目のどちらの行にも、両目を閉じるシェイプキーを選びます。この場合は、自分が片目だけを閉じても、アバターは両目を閉じます。

**笑って目を閉じたときのシェイプキーを確認する**には、① の行より下にある `eye.joy.eyeBlinkLeft`・`eye.joy.eyeBlinkRight` の行（同じ **eye** のまとまりの中にあります）を見ます。右の欄に入っているシェイプキーを、① の行に入っている普段のまばたきのシェイプキーと見比べてください。

| 入っているシェイプキー | 次にすること |
| --- | --- |
| 普段のまばたきと違うもの | `^ ^` の形のシェイプキーが自動で入っています。このまま「5. 保存して、Unity の中で動きを見る」へ進みます。 |
| 普段のまばたきと同じもの | 欄を押して、一覧から `^ ^` の形のシェイプキーを探して選びます。片目ずつに分かれていなければ、左目と右目の両方の行で、同じシェイプキーを選びます。`^ ^` の形のシェイプキーが無いアバターでは、普段のまばたきのままでかまいません。 |

ほかの動きのシェイプキーも選びたくなったら「[シェイプキーを自分で選ぶ](#シェイプキーを自分で選ぶ)」を見てください。

### 5. 保存して、Unity の中で動きを見る

1. ① **Save** を押します。選んだシェイプキーは、**Save** を押すまで保存されません。保存すると、**Save** のボタンが灰色になります。
2. ② **Preview** タブを開きます。
3. ③ **Avatar in scene** の欄に、Hierarchy のアバターをドラッグします。
4. ④ **Start preview** を押します。ボタンが **Stop preview** に変わります。
5. ⑤ **Try expressions** の「笑って目を閉じる」を押し、Face view で目が閉じることを確認します。`^ ^` の形のシェイプキーが入っていれば、目がその形になります。
6. 「口を開けて笑う」を押し、口が開くことを確認します。
7. 「ふつうの顔」を押して、普段の顔に戻します。
8. ボタンより下の **Inputs** にある `EyeClosedLeft` のスライダーを右へ動かし、アバターの左目（正面から見て右側）が閉じることを確認します。`EyeClosedRight` のスライダーでは、右目が閉じます。
9. 確認が終わったら **Stop preview** を押します。アバターが元に戻ります。

![設定エディタの Preview タブ](images/first-preview.png)

画像は、保存した後の画面です。**Try expressions** のボタンの数は、どの動きにシェイプキーを選んだかによって変わるので、画像より多いこともあります。

左目の行でも右目の行でも、両目を閉じるシェイプキーを選んだアバターでは、どちらのスライダーを動かしても両目が閉じます。

動かない所や、思ったのと違う動きをする所があれば、次の手順で直します。

1. **Stop preview** を押します。
2. **Avatar** タブで、うまく動かなかった行のシェイプキーを、「[4. まばたきと口の開きを確かめる](#4-まばたきと口の開きを確かめる)」と同じやり方で選び直します。
3. まばたきのシェイプキーを選び直したときは、`eye.joy`・`eye.angry`・`eye.sad` で始まるまばたきの行も見ます。選び直す前のシェイプキーが残っていれば、新しく選んだものに替えます。`^ ^` の形のシェイプキーが入っている行は、そのままにします。
4. もう一度 **Save** を押します。
5. **Preview** タブに戻り、④ **Start preview** を押して、もう一度動きを確認します。

自分の顔に合わせてアバターの顔が動くかどうかは、「[7. VRChat で試す](#7-vrchat-で試す)」で確認します。

### 6. アバターに設定を付ける

1. FTG のウィンドウに戻り、① **Check** を押します。「Check: 指摘はありません。」と出れば、次へ進みます。指摘が出たら「[Check で指摘が出た](#check-で指摘が出た)」を見てください。
2. Hierarchy でアバターを選びます。すると、② **Avatar in scene** に、そのアバターが自動で入ります。
3. ③ **Add Settings Component** を押します。ボタンの下に「（アバターの名前）に設定のコンポーネントを付けました。」と出ます。
4. Unity のメニューバーの **File** → **Save** で、シーンを保存します。

![Check のボタンと、アバターに設定のコンポーネントを付ける欄](images/first-attach.png)

コンポーネントは、Unity でアバターなどに付ける部品のことです。設定のコンポーネントが付いたかどうかを確認するには、Hierarchy でアバターを選び、Inspector（選んだものの中身が出るウィンドウ）を見ます。**Face Tracking Generator Settings** があれば、付いています。

FT の設定は、アップロードするときと、次の手順 7 で Build & Test をするときに、このコンポーネントが付いたアバターにだけ組み込まれます。付け忘れてもエラーは出ず、アバターの顔が動かないだけなので、注意してください。

### 7. VRChat で試す

VR 用の FT の機器で試すときは、VRChat より先に VRCFaceTracking を起動しておきます。

まず、試すためのアバターを作り、VRChat の中でそのアバターに着替えます。

1. アップロードのときと同じ VRChat SDK のウィンドウ（**VRChat SDK** → **Show Control Panel**）を開きます。
2. **Builder** タブの **Build & Test** を押します。アップロードせずに、自分の PC の中だけでアバターを試すためのボタンです。
3. ビルドが終わったら、VRChat を起動します。Web カメラで試すときは、VR ではなくデスクトップのモードで起動します。
4. Esc キーでメニュー（Quick Menu）を開き、大きなメニュー（Main Menu）に広げます。
5. **Avatars** の **SDK Test Avatars** に、Build & Test で作ったアバターが出ます。前にアップロードしたアバターとは別のもので、自分にだけ見えます。このアバターに着替えます。

Web カメラで試すときは、カメラを使う設定をオンにします。

1. Main Menu の **Settings** の **Tracking & IK** を開きます。
2. **Enable Selfie Expression** をオンにします。
3. Web カメラが複数あるときは、同じ画面の **Current Webcam Device** で、使うカメラを選びます。

最後に、アバターの顔が動くことを確認します。

1. ワールドの鏡の前に立ち、アバターの顔を見ます。
2. 声を出さずに、目を閉じたり、口を開けたりします。アバターの目と口が同じように動けば、FT は動いています。
3. 口角を上げて笑ったまま、目を閉じます。`^ ^` の形のシェイプキーが入っていれば、目がその形になります。

声を出している間は、アバターの口は、自分の口の形ではなく声に合わせて動きます。また、目が `^ ^` の形になるのは目を閉じたときだけなので、目を開けて笑ったときは、アバターの目も開いたままです。

うまく動かないときは、次を見てください。

| 症状 | 読む所 |
| --- | --- |
| 顔が動かない | 「[顔が動かない](#顔が動かない)」 |
| まばたきと口は動くのに、笑って目を閉じても `^ ^` の形にならない | 「[笑って目を閉じても形が変わらない](#笑って目を閉じても形が変わらない)」 |

FT は、アバターのメニュー（Expressions Menu。デスクトップでは R キーで開きます）にある **Face Tracking** で、オン・オフできます。最初はオンになっています。

試して問題が無ければ、いつもと同じように **Build & Publish** でアップロードします。これで、普段使うアバターでも顔が動くようになります。

FT の最初の設定は、ここまでで終わりです。笑った顔や怒った顔をもっと作り込みたいときは、次の「仕組み」を読んでから「[表情を作る](#表情を作る)」へ進みます。

## 仕組み

この章では、カメラや機器が読み取った顔の動きが、アバターの顔に伝わるまでを説明します。

### できること

- デスクトップでは Web カメラ、VR では VR 用の FT の機器を使って、アバターの顔を動かせます（「[デスクトップ（Selfie Expression）で使う](#デスクトップselfie-expressionで使う)」）。
- まばたき・口の開き・口角などの動きごとに、使うシェイプキーを選べます。
- 笑顔の `joy`、怒った顔の `angry`、悲しい顔の `sad` のような [State](#用語集)（切り替えて使う、顔の状態）を作れます。
- State ごとに、目や口の動き方を変えられます。涙や頬の赤らみを、その State の間だけ出しておくこともできます。
- State が切り替わる条件（[Transition](#用語集)）を、State どうしを線でつないだ図の上で設定できます（Unity の Animator を使ったことがあれば、それに似た画面です）。
- Expressions Menu に、State を選ぶ項目を出せます。
- State が切り替わる条件や、顔を動かす量を、VR 用の機器とデスクトップで別々に設定できます。

FTG は、アップロードするときと、Unity の Play Mode（再生ボタンを押して動かすモード）に入るときに、アバターへ FT の設定を自動で組み込みます。アバターに元からある、動きやメニューの設定のファイル（Animator のコントローラー、Expressions Menu、Expression Parameters）は書き換えません。

### トラッキング値とシェイプキー

![トラッキング値がシェイプキーを動かすまでの流れ](images/overview.png)

VRChat は、顔の各部分がどのくらい動いているかを、VR 用の FT の機器や Web カメラから 0〜1 の値で受け取ります。この値を[トラッキング値](#用語集)と呼びます。

トラッキング値は 102 個あり、名前は VRChat が決めています。たとえば左目を閉じると、`EyeClosedLeft`（左目の閉じ具合）が 1 に近づきます。この名前は、FTG の画面では **Key** の列に出ます。VRChat の Avatar Descriptor（アバターの基本の設定をするコンポーネント）では、トラッキング値は Tracking Keys と呼ばれています。

トラッキング値とシェイプキーは、直接は結び付けません。FTG では、間に [Face movement](#用語集) を挟みます。Face movement は、「左目のまばたき」のような顔の動き 1 つずつに名前を付けたものです。その動きをどのトラッキング値で起こすかと、その動きにどのシェイプキーを使うかを、別々に決められます。

Face movement の名前は、`eye.eyeBlinkLeft` のように「[Region](#用語集).名前」の形で、自分で付けられます。Region は、目や口など、顔を分けた部分のことです。**Create** で設定を作るときに元になる設定（テンプレート）には、[パーフェクトシンク](#シェイプキーを自分で選ぶ)で決められている 52 個の名前の Face movement が入っています。

トラッキング値・Face movement・シェイプキーの対応は、次の 2 つの設定ファイルに分けて保存されます。

- 表情の設定（`expression.jsonc`）: どのトラッキング値でどの Face movement を動かすかと、どんな State があるかを決めます。別のアバターでも使えます。
- アバターの設定（`avatar.jsonc`）: このアバターで、Face movement ごとにどのシェイプキーを動かすかを決めます。

![左目を閉じたときに、トラッキング値がシェイプキーに届くまでの例](images/value-flow.png)

上の図と次の表は、左目を閉じて `EyeClosedLeft` が 0.9 になったときの例です。

| State | 使われる Face movement | 動くシェイプキー |
| --- | --- | --- |
| [neutral](#用語集)（普段の顔） | `eye.eyeBlinkLeft` | 普段のまばたきのシェイプキー（最大 100 のうち 90 まで動きます） |
| `joy`（目の動き方を `joy` 用に変えてあるとき） | `eye.joy.eyeBlinkLeft` | `joy` 用に選んだシェイプキー（`^ ^` の形のものなど。同じく 90 まで動きます） |

シェイプキーが動く量は、表情の設定の [Curve](#用語集) と、アバターの設定の [Scale](#用語集) で変えられます。

### neutral と State

[neutral](#用語集) は最初の State で、ほかの State に切り替わっていないときの、普段の顔です。neutral では、どのトラッキング値でどの Face movement を動かすかが、目（eye）や唇（lip）などの [Region](#用語集) ごとに決まっています。

`joy` などの State に切り替わることを、「State に入る」と言います。State に入ると、その State 用の動き方を設定してある Region だけ、動き方が変わります。State 用の動き方を設定することを「上書きする」と言い、上書きしていない Region は、neutral と同じように動きます。たとえば `joy` で目の Region を上書きすると、`joy` の間だけ、まばたきで動くシェイプキーを `^ ^` の形のものに替えられます。

State と Transition をまとめたものを、[State Machine](#用語集) と呼びます。State は、Transition の条件を満たすと切り替わります。たとえば、「左右の口角の上がり具合を表すトラッキング値が、どちらも 0.8 を超えたら `joy` に入る」という条件を設定できます。State Machine は複数作って、同時に使えます。

声を出している間は、あご（jaw）・唇（lip）・舌（tongue）の Region の FT が止まり、代わりに VRChat のリップシンク（声に合わせて口を動かす機能）で口が動きます。どの Region を止めるかは、`expression.jsonc` の `stopWhileTalking` で決まっています。

### VR とデスクトップ

VR 用の機器と、デスクトップの Selfie Expression（Web カメラで顔の動きを読み取る VRChat の機能）では、同じ顔をしてもトラッキング値が違うことがあります。そのため FTG では、Transition・Curve・[Stop visemes](#stop-visemes)（声に合わせた口の動きを止める設定）を機器ごとに設定できます。分けて設定しなければ、どちらの機器でも同じ設定が使われます。設定のしかたは「[VR とデスクトップで分ける](#vr-とデスクトップで分ける)」にあります。

### 詳しい資料

- 設定ファイルの書き方と、内部の動き（英語）: リポジトリの README（https://github.com/kmnk/VRChat_FaceTrackingGenerator ）
- FT Measure（トラッキング値を表情ごとに測るアプリ）の使い方: FT Measure のマニュアル（https://github.com/kmnk/ft-measure/blob/master/docs/manual-ja/README.md ）

次の 3 つは、内部の仕組みを知りたい人向けの補足です。設定するだけなら、読まなくてかまいません。

- Face movement とシェイプキーの対応は、アバターの Avatar Descriptor にある Face Tracking（VRChat が標準で備えている FT の機能）に、[Blendshapes Set](#用語集) として書き込まれます。
- シェイプキーは VRChat が直接動かします。そのため FTG は、トラッキング値を Expression Parameters で同期しません。
- Transition の条件に使うトラッキング値だけは、VRChat の [Forward to Animator](#用語集) という機能で Animator に渡します。

## シェイプキーを自分で選ぶ

シェイプキーが自動で入らなかった Face movement や、別の形にしたい Face movement には、設定エディタの **Avatar** タブで、使うシェイプキーを自分で選びます。

1. **Face view** を開いておきます。
2. Face movement の行の右の欄を押します。シェイプキーの一覧が開きます。一覧は、名前で検索できます。
3. 一覧にあるシェイプキーにマウスを重ねます。そのシェイプキーを 100 にした顔が、Face view に出ます。
4. 使うシェイプキーを選びます。
5. **Save** を押します。

シェイプキーを選んでいない Face movement には *Not set* と出ます。その Face movement は使われません。*Not set* の数は、一覧の見出し（**Face movements**）の右に出ます。

行の下の小さな文字は、「`EyeClosedLeft` で動く」のように、その Face movement を動かすトラッキング値を表しています。*Not set* の行でも、シェイプキーを選ぶとどのトラッキング値で動くようになるかが分かります。

**シェイプキーの動きが強すぎるとき**は、行の **[Scale](#用語集)**（0〜1、既定は 1）を下げると弱められます。変わるのは、このアバターの設定だけです。

**Face movement を追加・変更するとき**は、次のように操作します。

| すること | 操作 |
| --- | --- |
| 追加する | **+ Add Face Movement** を押します。Region の見出しの右にある **+** からも追加できます。 |
| 名前を変える | Face movement の行を右クリックして **Rename…** を選びます。表情の設定とアバターの設定の両方で、名前が変わります。 |
| 消す | ゴミ箱のボタン（ゴミ箱の絵を表示できないときは **Del**）を押します。消せるのは、どの State でも使っていない Face movement だけです。 |

**パーフェクトシンク**は、名前の決まった 52 個のシェイプキーをアバターに用意して、顔を動かすやり方です。52 個の名前は、iPhone などで顔の動きを読み取る Apple の仕組み（ARKit）で決められています。この 52 個のシェイプキーが無いアバターでも、FTG は使えます。

青い **Perfect Sync** の印は、テンプレートの neutral に最初から入っている、パーフェクトシンクの 52 個の名前の Face movement に付きます。State 用の動き（`eye.joy.eyeBlinkLeft` など）や、自分で追加した動きには付きません。

**シェーダー（表面の見え方を決めるプログラム）で目や口を描いているアバター**では、シェイプキーの代わりに、マテリアルのプロパティ（シェーダーの設定値。Float と Range のもの）も一覧から選べます。選べるのは、**Face mesh** の欄に入っている顔の部品に使われているマテリアルのものです。State に合わせて、目や口の絵を変えたいときに使います。

- プロパティを選んだ Face movement は、State の **Fixed face movements**（State の間ずっと出しておく動き）でだけ使えます。
- 一覧でプロパティにマウスを重ねても、Face view の顔は変わりません。

### アバターに元からあるレイヤー

アバターには、手のジェスチャーで表情を変えるものなど、顔を動かす仕組みが元から入っていることがあります。こうした仕組みは、FX という Animator のコントローラーの中に、レイヤーという単位で入っています。FT が動いている間に止めるかどうかを、レイヤーごとに決めます。

設定エディタの Avatar タブの **Layers** に、アバターのレイヤーが並びます。次の表を見て当てはまる列にチェックを入れ、**Save** を押します。

| レイヤー | 入れるチェック |
| --- | --- |
| 手のジェスチャーで表情を変えるレイヤー | **Stop while FT** |
| 何もしなくても顔を動かすレイヤー（自動でまばたきさせるものなど） | **Mute while FT** |
| Expressions Menu で操作したときだけ動くレイヤー | 無し（そのままでかまいません） |

`Left Hand` と `Right Hand` という名前のレイヤーでは、最初から **Stop while FT** にチェックが入っています。

自動でまばたきさせるレイヤーを止めないと、自分の目に合わせて動くまぶたに、そのレイヤーのまばたきが重なってしまいます。

## 表情を作る

「はじめての FT」で作った設定には、`joy`・`angry`・`sad` の 3 つの State が入っています。どの State でも、アバターの目は自分の目に合わせて開いたり閉じたりし、閉じたときの形だけが State ごとに変わります。`angry` と `sad` では、その State の間、眉の形も変わります。

| State | 目を閉じる動き | State の間の眉 |
| --- | --- | --- |
| `joy` | `eye.joy.eyeBlinkLeft`・`eye.joy.eyeBlinkRight` | 普段と同じ |
| `angry` | `eye.angry.eyeBlinkLeft`・`eye.angry.eyeBlinkRight` | 下げて寄せる（`brow.angry.browDownLeft`・`brow.angry.browDownRight`） |
| `sad` | `eye.sad.eyeBlinkLeft`・`eye.sad.eyeBlinkRight` | 内側を上げる（`brow.sad.browInnerUpLeft`・`brow.sad.browInnerUpRight`） |

表に書いた `eye.joy.eyeBlinkLeft` などは、Face movement の名前です。それぞれにシェイプキーを選んでおくと、その State の間、選んだシェイプキーでアバターの顔が動きます。**Fill from Prefab** を押したときは、次のようにシェイプキーが自動で入ります。

- `joy` の目: `^ ^` の形のシェイプキーを、`笑い`・`Fcl_EYE_Joy` などの名前で探して入れます。見つからなければ、普段のまばたきと同じものを入れます。
- ほかの動き: 合う名前のシェイプキーを探して入れます。見つからなければ、普段の動きと同じものを入れます。普段の動きにも入っていなければ、自分で選ぶまで *Not set* のままです。

ここでは `joy` を例に、State の顔の作り方と直し方を説明します。

### State Machine のウィンドウを開く

設定エディタの **State Machine** のボタンを押すと、State Machine のウィンドウが開きます。Unity のメニューバーの **Tools** → **Kmnk** → **Face Tracking State Machine** からも開けます。

![State Machine のウィンドウ](images/state-machine.png)

オレンジ色の箱が、最初の State（neutral）です。画像では `joy` を選んでいるので、右側に `joy` の設定が出ています。

### State の顔を作る

ここでは、`joy` の間に目を閉じたときの、目の形を変えます。

1. 設定エディタの **Face view** のボタンで、顔を映すウィンドウを開いておきます。
2. 設定エディタの **Avatar** タブで、`eye.joy.eyeBlinkLeft`・`eye.joy.eyeBlinkRight` の右の欄を押します。
3. `^ ^` の形のものなど、使いたいシェイプキーを選びます。
4. 設定エディタの **Save** を押します。保存していない変更があるときは、State Machine のウィンドウの上にも **Save** が出ます。

State Machine のウィンドウのグラフ（State を線でつないだ図）で **joy** を選ぶと、右側に `joy` の設定が出ます。上の画像では、右側の **eye** の下にある 2 行が、目を閉じたときの設定です。

- 1 つの行が、「どのトラッキング値で、どの Face movement を動かすか」を表しています。
- 「`EyeClosedLeft` → `eye.joy.eyeBlinkLeft`」の行があるので、`joy` の間に左目を閉じると、`eye.joy.eyeBlinkLeft` に選んだシェイプキーが動きます。

State を選ぶと、Face view にその State の顔が出ます。テンプレートの `joy` で変わるのは目を閉じたときの形だけなので、Face view に出る目を開けた顔は、普段と同じに見えます。

![Face view の joy の顔](images/face-view-joy.png)

画像のアバターは、ぽんでろさんの「しなの」ちゃん（https://booth.pm/ja/items/6106863 ）です。

目を閉じた顔を見るには、「[Preview で確認する](#preview-で確認する)」の手順で「笑って目を閉じる」を押します。

**Region ごとの動かし方**は、State を選ぶと右側に出る **Regions** で、次の 3 つから選びます。

| 設定 | State の間の Region の動き |
| --- | --- |
| **Neutral** | 普段の顔（neutral）と同じように動きます。 |
| **Override** | その State のために追加した行の設定で動きます。テンプレートの `joy` では、目の Region（eye）が **Override** になっています。 |
| **Off** | neutral の動きを止めます。たとえば `joy` で唇の Region（lip）を **Off** にすると、`joy` の間は、FT で口角や唇が動かなくなります。 |

**Override** にした Region には、**+ Add Row** で行を追加します。

- 別の State から、同じ Region の行をコピーするときは、**Copy from** でその State を選び、**Copy** を押します。
- 行の **Movement** で **Don't move** を選ぶと、その行のトラッキング値では何も動かなくなります。
- 行の **Movement** で選べるのは、その行と同じ Region の Face movement だけです。

`joy` の間だけ使う Face movement が要るときは、行で選ぶ前に、次の手順で作っておきます。

1. 設定エディタの Avatar タブの **+ Add Face Movement** を押します。
2. `lip.joy.mouthSmileLeft` のように、「Region.State.名前」の形で入力して追加します。
3. 追加した行で、シェイプキーを選びます。

**頬の赤らみなどを、State の間ずっと出しておきたいとき**は、State Machine のウィンドウの **Fixed face movements** を使います。テンプレートの `joy` では、ここには何も入っていません。

1. **Fixed face movements** の **+ Add Face Movement** で、`cheek.joy.blush` のような Face movement を追加します。
2. どのくらい出すかを、0〜100 で決めます。
3. 設定エディタの Avatar タブで、その Face movement に使うシェイプキーを選びます。
4. **Save** を押します。

`angry` と `sad` も同じ仕組みで作ってあります。目の Region を上書きし、眉の形は **Fixed face movements** で決めています。

### Transition の条件を変える

テンプレートの 3 つの State は、それぞれ違う方法で切り替わります。自分で State の切り替え方を決めるときの見本にしてください。

| State | 使うトラッキング値 | 入る条件 | 出る条件 |
| --- | --- | --- | --- |
| `joy` | `MouthCornerPullLeft`・`MouthCornerPullRight` | 両方が 0.8 を超える | どちらかが 0.6 を下回る |
| `sad`（VR） | `MouthFrownLeft`・`MouthFrownRight` | 両方が 0.6 を超える | どちらかが 0.4 を下回る |
| `sad`（デスクトップ） | `MouthFrownLeft`・`MouthFrownRight` | 両方が 0.2 を超える | どちらかが 0.1 を下回る |
| `angry` | 無し（Transition がありません） | Expressions Menu でオンにする | Expressions Menu でオフにする |

表の値は目安です。State に入りにくいときや、意図しないときに入ってしまうときは、次の手順で値を変えて試してください。

1. State Machine のウィンドウの右上の **Input** で、使う機器を選びます。Web カメラなら **Desktop**、VR 用の機器なら **VR** です。この後で変える値は、選んだ機器でだけ使われます。
2. Transition（State の間の線）を選びます。`joy` に入る条件を変えるなら、neutral から joy へ向かう矢印の線です。右側の **Conditions** に、条件の値が出ます。

![Transition を選んだ State Machine のウィンドウ](images/state-machine-transition.png)

3. 条件の値（[しきい値](#用語集)）を変えます。State に入りにくければ下げ、意図しないときに入ってしまうなら上げます。
4. 入る条件の値を下げたときは、出る条件の値（joy から neutral へ向かう線を選ぶと出ます）も、それより低くします。
5. **Save** を押します。

どのくらいの値にすればよいか迷うときは、FT Measure で自分の顔を測って決める方法もあります（「[FT Measure で値の範囲を見る](#ft-measure-で値の範囲を見る)」）。

条件が 2 つ以上あるときは、条件の置き方で、切り替わり方が変わります。

- すべての条件を満たしたときに切り替えるには、1 本の Transition に条件を並べます。テンプレートの、`joy` に入るときの条件がこの形です。
- 条件のどれか 1 つを満たしたときに切り替えるには、同じ 2 つの State をつなぐ Transition を、条件の数だけ作ります。テンプレートの、`joy` から出るときの条件がこの形です。

### Preview で確認する

1. 設定エディタの **Preview** タブの **Avatar in scene** に、Hierarchy のアバターを入れます。
2. デスクトップの動きを見るときは、**Device** で **Selfie Expression** を選びます。**None** のままだと、VR として動きます。
3. **Start preview** を押します。
4. **Inputs** のスライダー（トラッキング値）を動かすと、それに合わせて顔と State が変わります。
5. **Try expressions** のボタンを押すと、スライダーがまとめて動き、顔が崩れやすい表情を試せます。
6. 確認が終わったら、**Stop preview** を押してアバターを元に戻します。

![Preview タブ](images/preview-tab.png)

2 つ以上の Face movement が、顔の同じ所を同時に強く動かしていると、**Try expressions** のボタンの下に重なりの数が出て、スライダーの下に警告が出ます。顔が崩れて見えるときは、警告に付いているボタンで、重なっている Face movement のどれかのシェイプキーを選び直すか、どれかを使わないようにします。

Preview は、Play Mode に入らずに使います（Play Mode の間は使えません）。Preview で顔を動かしても、アバターは書き換わりません。

### Live input を使って自分の顔で確認する

VR 用の FT の機器があれば、Preview タブの **Live input** を使って、自分の顔の動きでスライダーを動かせます。Web カメラ（Selfie Expression）では使えません。

1. VRChat を閉じます。
2. VR 用の FT の機器を使える状態にして、VRCFaceTracking を起動します。
3. VRCFaceTracking の **Send Port** の番号を、Live input の **Port** の番号と同じにします。どちらも、既定は 9000 です。
4. アバターの顔も動かすときは、**Start preview** を押しておきます。
5. Live input の **Start** を押します。値が届くと、ボタンの下に「受信中」と出て、スライダーが自分の顔に合わせて動きます。
6. 確認が終わったら、**Stop** を押します。

**Send Port** を変えたときは、元の値に戻してから VRChat を起動してください。

### Build & Test で確認する

設定を変えたら、「[7. VRChat で試す](#7-vrchat-で試す)」と同じ手順でビルドし、VRChat で確認します。

Transition の条件に合う顔をすると、その State に入ります。State に入っている間は、上書きした Region の動きと **Fixed face movements** が、その State のものになります。Expressions Menu にある State Machine のサブメニューから State を選んだときも同じです。

## AFK のアニメーション

AFK（VRChat で席を外している状態）の間に再生する、アニメーションのファイル（クリップ）を選べます。クリップは、設定エディタの Avatar タブにある **AFK animation (optional)** の枠に入れます。

**Fill from Prefab** を押すと、空いている枠に、アバターに元からある AFK のレイヤーのクリップが入ります。それで枠が埋まっていれば、ここでの操作は要りません。

枠は 6 つあります。

| 枠 | 空のときの動き |
| --- | --- |
| **Action Loop**・**FX Loop** | AFK のアニメーションが作成されません。 |
| **Action Intro**・**Action Outro**・**FX Intro**・**FX Outro** | 始まり（Intro）や終わり（Outro）のアニメーションを飛ばします。 |

2 つの Loop の枠にクリップが入っていれば、AFK のアニメーションが作成され、それを流すトグル（押すたびにオンとオフが切り替わる項目）も Expressions Menu に入ります。要らないときは、Loop の枠を空にします。

## デスクトップ（Selfie Expression）で使う

Selfie Expression は、PC の Web カメラで顔の動きを読み取る VRChat の機能です。VR 用の機器が無くても、デスクトップのモードで、FTG で作った表情を動かせます。

### Selfie Expression を有効にする

1. VRChat をデスクトップのモードで起動します。
2. Main Menu の **Settings** の **Tracking & IK** を開きます。
3. **Enable Selfie Expression** をオンにします。
4. **Current Webcam Device** で、使う Web カメラを選びます。

VRChat の動作が重いときは、同じ画面の **Selfie Expression Quality Level** で、読み取りの品質を下げます。

Web カメラの映像は PC の中で処理され、VRChat には送られません。

### 動くものと動かないもの

VRChat は、Selfie Expression がどのトラッキング値を送るかを公開していません。作者が 2026-11-16 に FT Measure で測った結果は、次のとおりです。

| 顔の動き | 測った結果 |
| --- | --- |
| まばたき・眉・口の開き・口角・唇 | 表情に合わせて動きました。 |
| 頬を膨らませる | ほとんど動きませんでした。 |
| 舌 | トラッキング値が届きませんでした。 |
| 目線 | トラッキング値が 0 のまま変わりませんでした。目線は、アバターの Avatar Descriptor にある Eye Look（目の動きの設定）で動きます。 |

### State に入りにくいとき

笑っても `joy` に入らないときを例に説明します。テンプレートの `joy` には、左右の口角のトラッキング値がどちらも 0.8 を超えると入ります。Web カメラでは、笑っても 0.8 まで届かないことがあります。

1. 設定エディタの **State Machine** のボタンで、State Machine のウィンドウを開きます。
2. 右上の **Input** を **Desktop** にします。
3. グラフで、neutral から joy へ向かう矢印の線を押します。
4. 右の **Conditions** の 2 つの 0.8 を、少し下げます（0.7 など）。
5. 0.6 以下まで下げるときは、joy から neutral へ向かう 2 本の線の 0.6 も、`joy` に入る値より低くします。
6. **Save** を押します。
7. 「[7. VRChat で試す](#7-vrchat-で試す)」と同じ手順で、もう一度試します。

ふつうに話しているだけで `joy` に入ってしまうときは、下げすぎです。

Web カメラを使ったときのトラッキング値を FT Measure で測っておくと、その範囲を見ながら、条件の値を決められます（「[FT Measure で値の範囲を見る](#ft-measure-で値の範囲を見る)」）。

## VR とデスクトップで分ける

VR 用の機器とデスクトップの Selfie Expression では、同じ顔をしても、トラッキング値の範囲が違うことがあります。そのため、一部の設定は機器ごとに分けられます。

機器ごとに設定できるもの:

- Transition（条件にするトラッキング値と、比べる値）
- State の設定の各行にある [Curve](#用語集)（トラッキング値に対して、どのくらい動かすか）
- State の Stop visemes

どちらの機器でも同じになるもの:

- State の一覧
- Expressions Menu
- State の設定の各行にある、トラッキング値と Face movement の組み合わせ
- Fixed face movements

### 機器を切り替えて設定する

1. State Machine のウィンドウの右上の **Input** で、設定を変える機器（**VR** か **Desktop**）を選びます。ツールバーの下の帯に、どちらの機器の設定を編集しているかが出ます。グラフには、その機器で使う Transition が出ます。

![Input を Desktop にした State Machine のウィンドウ](images/state-machine-desktop.png)

2. Transition を追加したり、条件を変えたりします。変わるのは、選んだ機器の設定だけです。

両方の機器で共通の Transition を変えると、VR 用とデスクトップ用の 2 つに分かれます。選んでいない機器の Transition は、元のまま残ります。

Preview がどちらの機器として動くかは、Preview タブの **Device** で決まります。

| Device | Preview で使う Transition と Curve |
| --- | --- |
| **Selfie Expression**・**Desktop (records)** | デスクトップのもの |
| それ以外の機器と **None** | VR のもの |

**Live input** を使っている間は、**Device** で何を選んでいても VR として動きます。

### FT Measure で値の範囲を見る

FT Measure は、いろいろな表情をしたときの、自分の顔のトラッキング値を測るアプリです。測った結果の記録を FTG に読み込むと、どのトラッキング値がどのくらい動くかを見ながら、しきい値を決められます。

FT Measure を使わなくても、FTG は使えます。読み込んだ記録は参考として表示するだけなので、FTG で作られる設定は変わりません。

測り方は FT Measure のマニュアル（https://github.com/kmnk/ft-measure/blob/master/docs/manual-ja/README.md ）にあります。測った後は、次の手順で記録を読み込みます。

1. 設定エディタの **Devices** タブを開きます。
2. **Add VR recording** か **Add Desktop recording** を押し、記録のファイル（`.jsonl`）を選びます。ファイルは、`avatar.jsonc` と同じ場所にある `Measurements/` フォルダにコピーされます。
3. **Save** を押します。記録が設定に登録されます。

![記録が無いときの Devices タブ](images/devices-tab.png)

4. **Recorded faces** の **Face** で、見たい表情を選びます。その表情をしたときの、トラッキング値ごとの範囲が出ます。

![記録を読み込んだ Devices タブ（VR の記録、mouth_smile の表情）](images/devices-recorded.png)

表の列は、左から **真顔**・**真顔で喋る**・**笑顔で喋る**・**Face** で選んだ表情の順です。選んだ表情の列の見出しには、`mouth_smile` のような名前が出ます。真顔のときより大きく動くトラッキング値が上に並び、ほとんど動かないものは薄く出ます。

画像の記録は、作者が 2026-11-16 に測ったものです。この記録の `MouthCornerPullLeft` は、真顔で喋っている間は 0.57 までしか上がらず、笑顔（mouth_smile）では 1.00 まで上がっています。`joy` に入るしきい値を、この 2 つの値の間（0.8 など）にすると、真顔で喋っても `joy` に入らず、笑うと入るようになります。

5. Preview タブの **Device** で、**VR (records)** か **Desktop (records)** を選びます（記録を読み込むと選べるようになります）。スライダーの下に、その機器の値の範囲が出ます。スライダーの値が範囲の外にあるときは、数字とスライダーの下の文字が黄色になります。その機器が送らないトラッキング値では、スライダーの下の文字がオレンジ色になります。

![Device を VR (records) にした Preview タブ](images/preview-records.png)

## State Machine の詳しい設定

### State と Transition を追加する

State Machine のウィンドウのグラフで、次のように操作します。

| すること | 操作 |
| --- | --- |
| State を追加する | 空いた所を右クリックして **Create State** を選びます。 |
| Transition を追加する | State を右クリックして **Make Transition** を選び、行き先の State を押します。 |
| 最初の State にする | State を右クリックして **Set as Default** を選びます。 |
| State を消す | State を右クリックして **Delete State** を選びます。 |
| State の位置を変える | State をドラッグします。 |
| 拡大・縮小する | マウスホイールを回します。 |
| 全体を表示する | **Frame All** を押します。 |
| 選んだ State を中央に表示する | **F** キーを押します。State を選んでいなければ、全体が表示されます。 |

### Expressions Menu から選べる State

State の **Selectable from menu** にチェックを入れると、Expressions Menu の State Machine のサブメニューに、その State のトグルが出ます。トグルをオンにしている間は、Transition の条件を満たしても、ほかの State に切り替わりません。トグルをオフにすると、最初の State に戻ります。

### Stop visemes

State の **Stop visemes** にチェックを入れると、その State の間は、声に合わせた口の動き（リップシンク）が止まります。舌を出した顔のように、口の形を決めてある State で使います。

**Stop visemes** を使えるのは、アバターの Avatar Descriptor にある Lip Sync が、**Viseme Blend Shape** か **Viseme Blend Shape Face Tracking** のときです。

### Curve

行の **Curve** は、トラッキング値（横）に対して、Face movement をどのくらい動かすか（縦）を決める曲線です。Curve の欄を押すと、Unity の曲線のウィンドウで編集できます。曲線の一番高い所が、その行で動かす最大の量になります。

Curve を直線から変えた行は、VRChat の Parameter Behavior という機能を使って動きます。この機能は使える数に上限があるので、そうした行を増やしたときは **Face tracking cost** を確認してください。**Face tracking cost** は、State Machine のウィンドウで State を選ぶと、右側の一番下に出ます。

| 表示の色 | 意味 |
| --- | --- |
| 赤 | VRChat の上限を超えています。Curve を直線から変えた行を減らしてください。 |
| 黄色 | パフォーマンスランクが、一番良い [Excellent](#excellent-でなくなる) から下がります。下がっても FT は動きます。 |

### State Machine を追加する

State Machine を 2 つ以上作ると、それぞれの State を組み合わせて使えます。たとえば、表情を切り替える `Emotion` とは別に、頬の色を切り替える `Cheek` を作り、`blush`（頬の赤らみ）と `pale`（青ざめた顔）という State を入れておきます。すると、どの表情のときにも、頬を赤くしたり青ざめさせたりできます。

1. State Machine のウィンドウの左上の一覧で、**New State Machine…** を選びます。
2. 名前を入れて **OK** を押します。使えるのは、英字・数字・`_` です。
3. グラフの空いた所を右クリックして、State を追加します。
4. 追加した State を選び、**Selectable from menu** にチェックを入れます。Expressions Menu から、その State を選べるようになります。

2 つの State Machine で、同じ Region を上書きしないようにしてください。同じ Region を上書きしていると、**Check** で指摘が出ます。

## 画面ごとの説明

画面に出ている項目の名前から、それが何をするものかを調べるための章です。

### FTG のウィンドウ

Unity のメニューバーの **Tools** → **Kmnk** → **Face Tracking Generator** で開きます。

| 項目 | 説明 |
| --- | --- |
| Settings file | 使う設定（`avatar.jsonc`）。最後に選んだものがプロジェクトごとに記憶され、次に開いたときも選ばれています。 |
| Avatar name | **Create** で作成される設定の名前。最後に入れたものがプロジェクトごとに記憶されます。 |
| Manual | このマニュアルを開きます。 |
| Help | 画面の説明を、日本語・英語・非表示から選びます。 |
| Create | **Avatar name** に入れた名前で、テンプレートから設定を作成します。`Assets/Kmnk/FaceTrackingGenerator/Settings/<名前>/` に、2 つのファイルが作成されます。 |
| Create from Folder… | 設定エディタの **Share** で書き出したフォルダを選び、その中の表情の設定から、新しい設定を作成します。 |
| Open Settings Editor | 設定エディタを開きます。 |
| Check | 保存した設定に問題が無いかを確認します。下の **Generate** で書き出した FX のコントローラーがあれば、それも確認します。 |
| Avatar in scene | 設定のコンポーネントを付けるアバター |
| Add Settings Component | アバターに設定のコンポーネントを付けます。 |
| Advanced: Generate files, Scenario check | 開くと、次の Generate と Scenario check が出ます。 |
| Generate（Advanced） | 生成されたコントローラーと Prefab Variant（アバターのプレハブをもとに作られる、別のプレハブ）を、`Assets/FaceTrackingGeneratorOutput/<名前>/` に書き出します。元のアバターは書き換えません。 |
| Scenario check (Play Mode)（Advanced） | FTG を開発するときの確認に使う機能です。普段は使いません。 |

**Scenario check** では、**scenario .txt** でシナリオ（顔の動かし方を書いたファイル）を選び、**Run scenario on the generated prefab** を押します。シナリオのとおりに顔が動き、その結果が記録されます。

### 設定エディタ

Unity のメニューバーの **Tools** → **Kmnk** → **Face Tracking Settings Editor** で開きます。ウィンドウのタイトルは **FT Settings Editor** です。

- 一番上の行: **Settings file**・**Reload**・**Save**・**Share**
- その下の行: **Face view** と **State Machine** のボタン

| 項目 | 説明 |
| --- | --- |
| Reload | 設定をファイルから読み直します。 |
| Discard | 保存していない変更を捨てます。変更を保存せずに別の設定を開こうとしたときの、確認のウィンドウに出るボタンです。 |
| Save | 設定を保存します。保存すると、設定ファイルの `//` のコメントは消えます。 |
| Unsaved changes | 保存していない変更があるときに出る表示です（State Machine のウィンドウにも出ます）。 |
| Share | 表情の設定を、フォルダに書き出したり（**Export expression…**）、読み込んだり（**Import expression…**）します。 |
| Resume | VRChat SDK のビルドが失敗した後、設定エディタが止まったままになったときに押すと、また操作できるようになります。 |

**Share** で書き出したり読み込んだりするのは、表情の設定だけです。アバターの設定は、書き出されず、読み込んでも上書きされません。保存していない変更があると **Share** は使えないので、先に **Save** を押します。

#### Avatar タブ

| 項目 | 説明 |
| --- | --- |
| Prefab | FT の設定を付けるアバターのプレハブ（`.prefab` のファイル）。Hierarchy にあるアバターを入れると、そのアバターの元になっているプレハブが入ります。 |
| Fill from Prefab | プレハブの中身をもとに、設定を自動で埋めます（下の「Fill from Prefab で埋まるもの」）。 |
| Face mesh | 顔のメッシュ（顔の形のデータが入っている部品） |
| Face movements | Face movement の一覧の見出し。右に、シェイプキーを選んだ数と *Not set* の数が出ます。 |
| Movement | 一覧の列。Face movement の名前が出ます。 |
| Blendshape / Property | 一覧の列。使うシェイプキーか、マテリアルのプロパティを選びます。 |
| Menu | FT と AFK のトグルを入れる Expressions Menu（下の「Expressions Menu にトグルが入らないとき」） |
| FT toggle name / AFK toggle name | Expressions Menu に入れる FT と AFK のトグルの名前 |
| Submenu name (optional) | トグルと State Machine のサブメニューをまとめて入れる、サブメニューの名前。テンプレートでは `Face Tracking` です。空にすると、トグルと State Machine のサブメニューが 1 つにまとまらず、元からある項目と一緒に Expressions Menu に並びます。 |
| AFK animation (optional) | AFK の間に再生するクリップ（「[AFK のアニメーション](#afk-のアニメーション)」） |
| Not set | シェイプキーをまだ選んでいない Face movement に出る表示 |
| (not in mesh) / (not in materials) | 選んだシェイプキーやプロパティが、アバターに見つからないときに赤く出ます。選び直してください。 |
| 行の下の「〜 で動く」 | その Face movement を動かすトラッキング値。決まった State の間だけ動くものには、「（Emotion が joy のとき）」のように、State の名前が付きます。 |
| 行の下の「固定」 | State の **Fixed face movements** で使っている Face movement に付く表示 |
| Perfect Sync | テンプレートの neutral に最初から入っている、パーフェクトシンクの動きに付く印 |
| unused | どの State でも使っていない Face movement に付く印 |
| Scale | 一覧の列。このアバターで Face movement を動かす量を、0〜1 で弱めます。 |
| + Add Face Movement | Face movement を追加します。小さなウィンドウ（**New face movement**）の **Name** に `Region.名前` の形で名前を入れ、**Add** を押します。やめるときは **Cancel** を押します。 |
| ゴミ箱 / Del | どの State でも使っていない Face movement を消します（ゴミ箱の絵を表示できないときは Del と出ます）。 |
| Rename… | Face movement の名前を、表情の設定とアバターの設定の両方で変えます。小さなウィンドウ（**Rename face movement**）に新しい名前を入れ、**Rename** を押します。 |
| Layers | アバターに元からあるレイヤーの一覧。どのコントローラー（**FX**・**Gesture**・**Action**）のレイヤーを見るかを、上の欄で選びます。 |
| Stop while FT | FT が動いている間、そのレイヤーで新しい表情に切り替わらないようにします。 |
| Mute while FT | FT が動いている間、そのレイヤーを丸ごと止めます。**FX** のレイヤーでだけ選べます。 |
| Remove | FT の設定をアバターに組み込むときに、そのレイヤーを取り除きます。元のコントローラーのファイルは変わりません。 |

**Prefab の欄に入れられないアバター**: プレハブとのつながりを外した（Unpack した）アバターと、FBX などのモデルのファイルを直接シーンに置いたアバターです。

**Fill from Prefab で埋まるもの**:

- 顔のメッシュと Expressions Menu: アバターから見つけたものを入れます。すでに別のものを選んでいても、入れ替わります。
- *Not set* の Face movement: Face movement と同じ名前のシェイプキーを入れます。
- *Not set* のまばたき・口角・`joy` の目: 多くのアバターで使われている名前（`vrc.blink_left`・`まばたき`・`笑い` など）のシェイプキーも探して入れます。
- 空いている AFK のアニメーションの枠: アバターに元からある AFK のレイヤーのクリップを入れます。

**Expressions Menu にトグルが入らないとき**:

- **Menu** には、アバターの Expressions Menu か、そのサブメニューを選びます。空のままなら、トグルと State Machine のサブメニューは、Expressions Menu の一番上の階層に入ります。
- アバターに Expressions Menu が無いと、トグルと State Machine のサブメニューは入りません。このときは、**Check** で指摘が出ます。
- メニューの項目がいっぱいのときも、入らないことがあります。このときは、Unity の Console ウィンドウ（お知らせやエラーが出るウィンドウ）に `notice: menu:` で始まる文が出ます。空きのあるサブメニューを **Menu** で選んでください。

**Face movement の名前のうち、Region の部分を変えられないとき**: neutral やほかの State の行で使っている Face movement では、Region の部分（最初の `.` より前）を変えられません。

**Perfect Sync の印が付かないとき**: neutral から外した動きには、印が付きません。

#### Preview タブ

| 項目 | 説明 |
| --- | --- |
| Avatar in scene | 顔を試すアバター。Hierarchy からドラッグして入れます。 |
| Start preview / Stop preview | シーンにあるアバターで、顔を試します。止めると、アバターが元に戻ります。 |
| Device | どの機器の値の範囲を、スライダーの下に出すかを選びます（**None** では出ません）。VR とデスクトップのどちらの設定で動くかも、ここで決まります（「[機器を切り替えて設定する](#機器を切り替えて設定する)」）。 |
| Menu | Expressions Menu で State を選んだときの顔を試します。 |
| Inputs | トラッキング値のスライダーが並ぶ部分の見出し |
| Reset | スライダーを 0 に戻します。 |
| Try expressions | スライダーをまとめて動かし、顔が崩れやすい表情を試します。 |
| 重なり | 顔の同じ所を動かしている Face movement の、重なりの数 |
| 〜 を選び直す / 〜 を使わない | 重なりの警告に付いているボタン。その Face movement のシェイプキーを選び直すか、*Not set* に戻します。 |
| Weights | 各シェイプキーが、何によってどのくらい動いているかの一覧 |
| Amount / Source | Weights の列。シェイプキーが動いている量と、動かしているもの（トラッキング値か、State の **Fixed face movements**）が出ます。 |
| Live input（Start / Stop） | VRCFaceTracking から届いた値でスライダーを動かします。**Port** には、値を受け取るポートの番号を入れます。 |

**Try expressions** には、次のボタンのうち、表情の設定で使っている動きに合うものだけが出ます: **ふつうの顔**・**笑って目を閉じる**・**口を開けて笑う**・**口を大きく開ける**・**目を見開く**・**横を見る**。**Help** で日本語を選んでいないときは、ボタンの名前が英語で出ます。

#### Devices タブ

| 項目 | 説明 |
| --- | --- |
| Recordings | 読み込んだ記録の一覧の見出し。記録が無いときは、記録を読み込むと何が分かるかの説明が出ます。 |
| Add VR recording / Add Desktop recording | FT Measure の記録を `Measurements/` フォルダにコピーします。**Save** を押すと、設定に登録されます。 |
| × | 記録を設定から外します。**Save** を押すと、`Measurements/` フォルダにコピーされたファイルも消えます。 |
| Recorded faces | 測ったときの表情ごとの、トラッキング値の範囲 |
| Face | どの表情の値を見るかを選びます。 |
| VR / Desktop | どちらの機器の記録を見るかを選びます。State Machine のウィンドウの **Input** も、一緒に切り替わります。 |

### State Machine のウィンドウ

Unity のメニューバーの **Tools** → **Kmnk** → **Face Tracking State Machine** で開きます。ウィンドウのタイトルは **FT State Machine** です。

| 項目 | 説明 |
| --- | --- |
| 左上の一覧 | 表示する State Machine を選びます。State Machine の追加（**New State Machine…**）・名前の変更（**Rename "<名前>"…**）・削除（**Delete "<名前>"…**）も、この一覧から行います。 |
| New state machine / Rename state machine | State Machine の名前を入れる小さなウィンドウ。**OK** を押すと決まります。 |
| Save | 設定を保存します。保存していない変更があるときに出ます。 |
| × | 行や条件を消します。 |
| + State Machine | State Machine を作成します。State Machine が 1 つも無いときに出ます。 |
| + State | State を追加します。グラフの空いた所を右クリックして **Create State** を選んでも追加できます。 |
| Input | 設定を変える機器（**VR** か **Desktop**）を選びます。 |
| Frame All | グラフ全体を表示します。 |
| **F** キー | 選んだ State を中央に表示します。State を選んでいなければ、全体を表示します。 |
| State | 選んだ State の名前。ここで書き換えられます。最初の State には **(default)** と出ます。 |
| Selectable from menu | チェックを入れると、その State を Expressions Menu から選べるようになります。 |
| Stop visemes | チェックを入れると、その State の間は、声に合わせた口の動き（リップシンク）が止まります。 |
| Regions | State の、Region ごとの設定の見出し |
| Neutral / Override / Off | Region の動かし方。普段の顔（neutral）と同じに動かすか、この State の行で上書きするか、止めるかを選びます。 |
| + Add Row | **Override** にした Region に、行を追加します。追加できるトラッキング値が無いときは **(every key is written)** と出ます。 |
| Add Key・Remove Key | トラッキング値を追加・削除します。最初の State を選び、Region の見出しを右クリックすると出ます。 |
| Don't move | その行のトラッキング値では、何も動かさないようにします。 |
| Copy from / Copy | **Copy from** でコピー元の State を選び、**Copy** を押すと、その State の、同じ Region の行がコピーされます。選べるのは、その Region を **Override** にしている State です。 |
| Key / Movement / Curve | 1 つの行に並ぶ欄。左から、トラッキング値の名前、動かす Face movement、Curve です。 |
| New face movement… | Face movement を追加する小さなウィンドウを開きます。行の **Movement** の選択肢と、**Fixed face movements** の **+ Add Face Movement** のメニューにあります。 |
| Curve | トラッキング値に対して、Face movement をどのくらい動かすか（「[Curve](#curve)」） |
| Fixed face movements | State の間ずっと出しておく Face movement と、その量（0〜100） |
| Make Transition / Set as Default / Delete State | State を右クリックすると出るメニュー。順に、Transition を追加する、最初の State にする、State を消すための項目です。 |
| Duration | 選んだ Transition で、State が切り替わるのにかかる秒数 |
| Transition | 選んだ Transition が、どの State からどの State への切り替えかを表示します。 |
| Conditions | 選んだ Transition の条件。**+ Add Condition** で条件を追加します。 |
| Remove Transition | 選んだ Transition を消します。 |
| Face tracking cost | この設定から生成されるもの（下の表の 3 つ）の数と、パフォーマンスランク。State を選ぶと、右側の一番下に出ます。 |
| Open Settings Editor | 設定が開かれていないときに、設定エディタを開きます。 |

**Face tracking cost** に出る数の上限は、次のとおりです。

| 項目 | 上限 |
| --- | --- |
| Parameter Behaviors | 128（VRChat の上限） |
| Expression instructions | 2048（VRChat の上限） |
| Face Tracking Operations | 2000（超えると、パフォーマンスランクが [Excellent](#excellent-でなくなる) から下がります） |

### Face view

Unity のメニューバーの **Tools** → **Kmnk** → **Face Tracking Face View** か、設定エディタの **Face view** のボタンで開きます。ウィンドウのタイトルは **FT Face View** です。プレハブの顔が、シーンとは別に表示されます。

| 場面 | 表示される顔 |
| --- | --- |
| シェイプキーの一覧でマウスを重ねている間 | そのシェイプキーを 100 にした顔 |
| Preview を動かしている間 | Preview で動かしている顔 |
| State を選んだとき | その State の顔 |

顔の見え方は、次の操作で変えられます。

| すること | 操作 |
| --- | --- |
| 顔を回す | ドラッグします。 |
| 見る高さを変える | **Height** を動かします。 |
| 向きを戻す | **Reset view** を押します。 |

### Settings Component

**Add Settings Component** でアバターに付く、設定のコンポーネントです。Inspector には **Face Tracking Generator Settings** という名前で出ます。使っている設定のファイルが表示され、ここから設定エディタで開くこともできます。右上の **?** を押すと、このマニュアルの GitHub のページが開きます。

## 用語集

| 言葉 | 意味 |
| --- | --- |
| トラッキング値 | VRChat が受け取る、顔の各部分の動きの量（0〜1）。`EyeClosedLeft`・`JawOpen` などの名前があり、画面では **Key** の列に出ます。 |
| Face movement | 表情の設定で使う、顔の動き 1 つずつの名前。`eye.eyeBlinkLeft` のように「Region.名前」の形で付けます。どのシェイプキーを使うかは、アバターの設定で選びます。 |
| Region | 目（eye）・唇（lip）など、顔を分けた部分。State では、この単位で動き方を上書きできます。 |
| neutral | 最初の State。ほかの State に入っていないときの、普段の顔です。 |
| State | `joy` などの、切り替えて使う顔の状態。Region の上書きと、**Fixed face movements** を設定できます。 |
| State Machine | State と Transition をまとめたもの。複数作って、同時に使えます。 |
| Transition | State から別の State への切り替え。どのトラッキング値がいくつになったら切り替えるかの条件を設定します。 |
| しきい値 | Transition の条件で、トラッキング値と比べる値 |
| Curve | トラッキング値に対して、Face movement をどのくらい動かすかを決める曲線。一番高い所が、動かす最大の量（0〜1）になります。 |
| Scale | Face movement を動かす量を、アバターごとに弱めるための値 |
| Blendshapes Set | VRChat が標準で備えている FT の機能で使う、シェイプキーの組。FTG では、Region と State ごとに生成されます。 |
| Forward to Animator | トラッキング値を Animator のパラメータに渡す VRChat の機能。FTG では、Transition の条件に使うトラッキング値だけを渡します。 |
| Forwarded Parameters | Forward to Animator で渡すパラメータの数。10 を超えると、パフォーマンスランクが Excellent から下がります。 |
| Excellent | VRChat のパフォーマンスランク（アバターの重さの評価）で、一番良いランク |
| シェイプキー | アバターの顔などの形を変える仕組み。Unity と FTG の画面では Blendshape と出ます。 |
| プレハブ | アバターなどをまとめたファイル（`.prefab`） |
| Hierarchy | シーンに置いたものの一覧が出る、Unity のウィンドウ |
| Project | プロジェクトのファイルの一覧が出る、Unity のウィンドウ |
| Inspector | 選んだものの中身が出る、Unity のウィンドウ |
| Expressions Menu | VRChat の中で、使っているアバターの表情や機能を切り替えるメニュー |

## 動作環境

- Unity 2022.3（VRChat の推奨バージョン）
- VRChat SDK - Avatars 3.10.6 以上
- NDMF 1.14.7 以上 2.0.0 未満（FTG と一緒に入ります）
- PC 版の VRChat（Android（Quest）版の VRChat で動くかどうかは、確認していません）

顔の動きを読み取る機器:

- デスクトップで使うとき: Web カメラ。VRChat の Selfie Expression で顔の動きを読み取ります（VRChat の有料プラン VRC+ に入っていなくても使えます）。
- VR で使うとき: VR 用の FT の機器と VRCFaceTracking。VRCFaceTracking は、Steam 版の 2026-11-02 の更新「Avalonia Update」以降のバージョンが必要です。Steam 版は自動で更新されます。

## 入れ方

FTG は、VRChat 用のパッケージの形式（VPM）で配布しているので、VCC か ALCOM で入れます。VCC の画面での操作は、「[1. FTG を入れる](#1-ftg-を入れる)」で画像を付けて説明しています。

1. NDMF のリポジトリを追加します: `https://vpm.nadena.dev/vpm.json`
2. FTG のリポジトリを追加します: `https://kmnk.github.io/vpm-repos/index.json`
3. Unity でプロジェクトを閉じます。
4. パッケージの一覧で **Face Tracking Generator** を追加します。
5. Unity でプロジェクトを開き、メニューバーの **Tools** → **Kmnk** → **Face Tracking Generator** を押します。

![FTG のウィンドウ](images/generator-window.png)

NDMF のリポジトリを追加すると、Modular Avatar（アバターを改変するための別のツール）もパッケージの一覧に出ますが、FTG に必要なのは NDMF だけです。Modular Avatar が入っているプロジェクトでも、FTG は使えます。

リポジトリを追加できないときは、「[付録: zip から入れる](#付録-zip-から入れる)」を見てください。

## 更新と削除

### 更新のしかた

1. Unity でプロジェクトを閉じます。
2. VCC か ALCOM のパッケージの一覧で、新しいバージョンを選びます。

**Create** で作成された設定（`Assets/Kmnk/FaceTrackingGenerator/Settings/`）は、更新しても残ります。

`Packages/dev.kmnk.face-tracking-generator/` の中には、自分のファイルを置かないでください。更新すると消えます。

### 消し方

1. Hierarchy でアバターを選びます。
2. Inspector の **Face Tracking Generator Settings** の名前を右クリックして、**Remove Component** を選びます。
3. Unity でプロジェクトを閉じます。
4. パッケージの一覧から Face Tracking Generator を外します。
5. 次のフォルダも、要らなければ消します。
   - `Assets/FaceTrackingGeneratorOutput/`: 生成されたもの
   - `Assets/Kmnk/FaceTrackingGenerator/Settings/`: 自分で作った設定

## 困ったとき

### 顔が動かない

「はじめての FT」の手順を終えてもアバターの顔が動かないときは、次のことを上から順に確認してください。

1. 着ているアバターは、**SDK Test Avatars** にあるものですか。前にアップロードしたアバターは、アップロードし直すまで変わりません。
2. Expressions Menu の **Face Tracking** で、FT がオンになっていますか。
3. デスクトップで試すとき: Main Menu の **Settings** の **Tracking & IK** で、**Enable Selfie Expression** がオンになっていて、使う Web カメラが選ばれていますか。
4. VR 用の FT の機器で試すとき: VRCFaceTracking は起動していますか。
5. Unity の Hierarchy でアバターを選ぶと、Inspector に **Face Tracking Generator Settings** が出ますか。出なければ「[6. アバターに設定を付ける](#6-アバターに設定を付ける)」に戻ります。
6. 設定エディタの Avatar タブで、まばたきと口の開きのシェイプキーを選び、**Save** を押しましたか。*Not set* のままなら「[4. まばたきと口の開きを確かめる](#4-まばたきと口の開きを確かめる)」に戻ります。

Unity で設定を直したときは、もう一度 **Build & Test** を押し、作り直したアバターに着替えます。なお、カメラや機器から顔の動きが VRChat に届いていない間は、アバターは FT を使っていないときの表情に戻ります。

それでも動かないときは、次の表から当てはまるものを探してください。

| 状況 | 理由と直し方 |
| --- | --- |
| 笑ったときなどに、目が閉じなくなる | 設定エディタの Avatar タブで、`eye.joy`・`eye.angry`・`eye.sad` の `eyeBlinkLeft`・`eyeBlinkRight` に、*Not set* の行が無いかを確認します。あれば **Fill from Prefab** を押し、続けて **Save** を押します。 |
| 口だけが動かない | 声を出している間は、アバターの口は、自分の口の形ではなく声に合わせて動きます。声を出していないのに口が動かないときは、マイクに周りの音が入っていないかを確認してください。 |
| VR 用の機器で使う VRCFaceTracking が古い | Steam 版の 2026-11-02 の更新「Avalonia Update」より前のバージョンは、値の送り方が違うので、FTG の設定では顔が動きません。VRCFaceTracking を更新してください。 |
| アバターに、別の FT の設定が既にある（**Check** で指摘が出ます） | Avatar Descriptor の Face Tracking に既に設定があると、FTG はその設定を残し、自分の設定を書き込みません。FTG の設定を使うには、下の手順で上書きします。 |

別の FT の設定を、FTG の設定で上書きする手順:

1. アバターのプロジェクトのフォルダにある `Assets/Kmnk/FaceTrackingGenerator/Settings/<名前>/avatar.jsonc` を、メモ帳などで開きます。
2. `"overwriteFaceTracking": false` の `false` を、`true` に書き換えて保存します。
3. 設定エディタの **Reload** を押します。

### 笑って目を閉じても形が変わらない

1. 設定エディタの Avatar タブで、`eye.joy.eyeBlinkLeft`・`eye.joy.eyeBlinkRight` の右の欄を見ます。普段のまばたきと同じシェイプキーが入っていれば、`^ ^` の形のものに選び直し、**Save** を押します。
2. Preview タブで **Start preview** を押してから「笑って目を閉じる」を押し、目が `^ ^` の形になるかを確認します。
3. Preview では `^ ^` の形になるのに、VRChat の中では普段のまばたきになるときは、笑ったときの口角のトラッキング値が、`joy` に入る条件に届いていない可能性があります。「[State に入りにくいとき](#state-に入りにくいとき)」の手順で、条件の値を下げます。

アバターに `^ ^` の形のシェイプキーが無ければ、笑って目を閉じても、普段のまばたきと同じ形になります。

### Check で指摘が出た

指摘の文には、英語で出るものもあります。また、直さなくてよい指摘もあります。

| 指摘 | 対処 |
| --- | --- |
| `layer 'Left Hand' is not in FX`（`Right Hand` も同じ） | 直さなくても、FT の設定はアバターに組み込まれます。そのまま次の手順へ進んでください。 |
| `left/right:` で始まり `has no right side` で終わる | 左の行にだけシェイプキーが入っています。右の行でもシェイプキーを選びます。 |
| Face Tracking に、既に設定があります。 | 「[顔が動かない](#顔が動かない)」の「アバターに、別の FT の設定が既にある」を見てください。 |

設定エディタで直した後は、**Save** を押してから、もう一度 **Check** を押します。

`Left Hand` の指摘を消したいときは、設定エディタの Avatar タブの **Layers** で、その行の **Stop while FT** のチェックを外します。

表に無い指摘が出たときは、指摘の文に出ている名前（`eye.eyeBlinkLeft` など）の行を、設定エディタで見直してください。それでも分からなければ、指摘の文を添えて、「[問い合わせ](#問い合わせ)」の連絡先に知らせてください。

### まばたきが重なる

アバターに、自動でまばたきさせるレイヤーが元から入っていると、自分の目に合わせて動くまぶたに、そのレイヤーのまばたきが重なります。設定エディタの Avatar タブの **Layers** で、そのレイヤーの **Mute while FT** にチェックを入れ、**Save** を押してください。

neutral で `EyeClosedLeft` か `EyeClosedRight` を使っていれば、Avatar Descriptor の Eye Look で設定したまばたきは重なりません。Eye Look の Eyelids Type が、自動で Face Tracking に変わるためです。

### Excellent でなくなる

Excellent は、VRChat のパフォーマンスランク（アバターの重さの評価）で、一番良いランクです。Excellent でなくなっても、FT は動きます。

| 原因 | 対処 |
| --- | --- |
| Transition の条件に使うトラッキング値の数が 10 を超えた（[Forwarded Parameters](#用語集)） | 条件に使うトラッキング値の種類を減らします。 |
| VR とデスクトップで Curve を分けた | State Machine のウィンドウの **Face tracking cost** を見て、Face Tracking Operations が 2000 を超えていれば、機器で分けたすべての行の Curve を、VR とデスクトップで同じ形に戻します。 |

Curve を機器で分けた行が 1 つでもあると、Blendshapes Set の数が 2 倍になり、Face Tracking Operations も増えます。

### 目線が動かない

目線を目のボーン（目を回すための骨組み）で動かすアバターでは、FT で目線が動かないことがあります。次の手順で設定を書き換えてください。

1. アバターのプロジェクトのフォルダにある `Assets/Kmnk/FaceTrackingGenerator/Settings/<名前>/avatar.jsonc` を、メモ帳などで開きます。
2. `"eyeGazeMode"` の `"FaceTracking"` を、次のどちらかに書き換えて保存します。
   - `"Both"`: シェイプキーとボーンの両方で目線を動かします。
   - `"BoneRotation"`: ボーンだけで目線を動かします。
3. 設定エディタの **Reload** を押します。

### ウィンドウが止まったまま

VRChat SDK がビルドしている間は、設定エディタ・Face view・State Machine のウィンドウが止まります。ビルドが失敗した後も止まったままのときは、**Resume** を押してください。

### NDMF の Manual Bake で FT の設定が組み込まれない

NDMF の Manual Bake（アップロードせずに、変換後のアバターを Unity の中に作る機能）を使うと、FTG はエラーで止まり、FT の設定が組み込まれません。Play Mode かアップロードで確認してください。

### Live input の後に VRChat で顔が動かない

Live input を使うために VRCFaceTracking の **Send Port** を変えたときは、元の値に戻してから VRChat を起動してください。

## 問い合わせとライセンス

### 問い合わせ

不具合の報告と問い合わせは、BOOTH のメッセージか、GitHub の Issues（https://github.com/kmnk/VRChat_FaceTrackingGenerator/issues ）で受け付けています。返事ができないこともあります。

次のことには対応していません。

- アバターごとの設定を、作者が代わりに作ること
- シェイプキーを、作者が代わりに選ぶこと
- 表情を改変するほかのツールと組み合わせたときの動作
- VRCFaceTracking と FT の機器の設定
- 2026-11-02 の「Avalonia Update」より前の VRCFaceTracking での動作
- Unity 2022.3 以外での動作
- Android 版の VRChat での動作

### ライセンスと無保証

FTG は MIT ライセンスです（パッケージの `LICENSE.txt`）。無保証で配布しているので、FTG を使ったことで損害が生じても、作者は責任を負いません。使うかどうかは、ご自身の判断と責任でお願いします。

## 付録: zip から入れる

VCC か ALCOM に FTG のリポジトリを追加できないときは、zip のファイルから FTG を入れられます。

1. NDMF のリポジトリ（`https://vpm.nadena.dev/vpm.json`）を、VCC か ALCOM に追加しておきます。
2. GitHub の Releases（https://github.com/kmnk/VRChat_FaceTrackingGenerator/releases ）から、`dev.kmnk.face-tracking-generator-<バージョン>.zip` をダウンロードします。
3. zip を、消さずに置いておけるフォルダに展開します。展開したフォルダのすぐ下に `package.json` があることを確認します。
4. VCC の **Settings** の **Packages** にある **User Packages** の **Add** で、展開したフォルダを選びます。
5. アバターのプロジェクトの **Manage Project** で **Face Tracking Generator** を追加します。

この入れ方では、新しいバージョンが出ても、パッケージの一覧からは更新できません。更新するときは、新しいバージョンの zip を展開し、**User Packages** に登録したフォルダを、新しいフォルダに入れ替えてください。

消し方は、VCC で入れたときと同じです（「[消し方](#消し方)」）。
