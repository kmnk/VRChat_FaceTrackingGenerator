# Face Tracking Generator マニュアル

Face Tracking Generator（FTG）は、VRChat のアバターの顔を、自分の顔の動きに合わせて動かす設定（フェイストラッキング、FT）を作るツールです。Unity の中で使います。デスクトップの VRChat なら Web カメラだけで動くので、VR の FT の機器が無くても使えます。

## はじめての FT（顔を動かすまで）

この章の手順を上から順に進めると、VRChat の中で、アバターのまばたきと口が自分の顔に合わせて動くようになります。笑いながら目を閉じたときに、ふだんのまばたきとは別の `^ ^` の形で閉じるようにもできます（この形を持っているアバターだけです）。

必要なもの:

- VRChat にアップロードしたことのあるアバターの、Unity のプロジェクト（VCC か ALCOM で作ったもの）
- VRChat SDK - Avatars 3.10.6 以上。前に作ったプロジェクトでは古いことがあります。手順 1 で確認します
- PC 版の VRChat
- デスクトップで試すときは Web カメラ（VRC+ は要りません）。VR で試すときは FT の機器と、機器の値を VRChat に送る PC のアプリ VRCFaceTracking（Steam で配布されています）
- FTG と、FTG が使う NDMF（どちらも手順 1 で入れます）

詳しい条件は「[動作環境](#動作環境)」にあります。

### 1. FTG を入れる

VCC（か ALCOM）で、アバターのプロジェクトに FTG を入れます。FTG は、NDMF というツールを使って動くので、NDMF も一緒に入ります。

1. VCC の **Settings** の画面を開き、上の ① **Packages** を押します
2. リポジトリ（パッケージの配り元）を 2 つ追加します。② **Add Repository** を押し、出てきた ③ **Repository Listing URL** の欄に 1 つ目の URL を入れて、④ **Add** を押します。確認の画面が出たら **I Understand, Add Repository** を押します。**Installed Repositories** の一覧に追加したリポジトリが出たら、2 つ目の URL でも ② から同じことをします
   - 1 つ目（NDMF）: `https://vpm.nadena.dev/vpm.json`
   - 2 つ目（FTG）: `https://kmnk.github.io/vpm-repos/index.json`

画像は、2 つ目の URL を入れて、**Add** を押す前の画面です（VCC 2.4.5）。画像の赤い枠と番号は、手順の中の同じ番号の所です。この後の画像でも同じです。

![VCC の Settings の Packages でリポジトリを追加する](images/first-vcc.png)

3. Unity でプロジェクトを開いていたら閉じます
4. VCC のプロジェクトの一覧（**Projects**）で、アバターのプロジェクトの **Manage Project** を押します。パッケージの一覧が出ます
5. 一覧の **VRChat SDK - Avatars** のバージョンが 3.10.6 より古ければ、その行に出ている新しいバージョンを選んで更新します
6. 一覧の **Face Tracking Generator** の右の **+** を押して追加します
7. Unity でプロジェクトを開きます。メニューバーの **Tools** に **Kmnk** があれば、FTG が入っています

リポジトリを追加できないときは「[付録: zip から入れる](#付録-zip-から入れる)」を見てください。

### 2. FT の設定を作る

1. Unity のメニューバーの **Tools** → **Kmnk** → **Face Tracking Generator** を開きます。FTG のウィンドウが開きます
2. ① **Avatar name** に、設定の名前（アバターの名前など）を入れます
3. ② **Create** を押します。**Settings file** に `avatar` と出れば、設定ができています

![FTG のウィンドウで設定を作る](images/first-create.png)

ウィンドウの説明は、右上の **Help** で日本語・英語・非表示に切り替えられます。画像は日本語で撮っています。英語で出ているときは **日本語** を選んでください。この後の手順に書いた画面の文も、日本語のときのものです。

設定は、`Assets/Kmnk/FaceTrackingGenerator/Settings/<名前>/` に 2 つのファイルとして作られます。中身はこの章では触りません。

### 3. アバターを入れて、自動で埋める

1. アップロードのときに使ったシーンを開きます。Hierarchy（シーンに置いたものの一覧のウィンドウ）に、アバターの名前があることを見ます
2. FTG のウィンドウの **Open Settings Editor** を押します。設定エディタが開きます。この手順と次の手順 4 は、設定エディタの **Avatar** タブで行います
3. Hierarchy にあるアバターを、設定エディタの ① **Prefab** の欄へドラッグします。欄には、そのアバターの元のプレハブ（アバターの `.prefab` のファイル）が入ります
4. ② **Fill from Prefab** を押します。**Face mesh** の欄に顔の部品の名前が入り、下の一覧の一部にシェイプキーの名前が入ります

![設定エディタの Prefab と Fill from Prefab](images/first-prefab.png)

画像では、欄に入ったアバターの名前と顔の部品の名前を、灰色で隠しています。この後の画像でも同じです。

**Fill from Prefab** は、アバターの顔の部品と、シェイプキーを自動で埋めます。シェイプキーは、アバターの顔の形を少しずつ変える仕組みで、まばたき・口の開き・笑った目などがそれぞれ 1 つのシェイプキーになっています。アバターのシェイプキーの名前が FTG の知っている名前と合えば、自動で入ります。

欄の下に「Hierarchy の「（アバターの名前）」は、Project のプレハブから置かれていないため、Prefab に入れられませんでした。」と出たときは、Project ウィンドウ（プロジェクトのファイルの一覧。アバターを Hierarchy へドラッグしたときの、ドラッグ元のウィンドウ）で、アバターの `.prefab` のファイルを探し、欄へドラッグしてください。Hierarchy のアバターを置いたときに使ったファイルです。

### 4. まばたきと口の開きを確かめる

設定エディタの一覧（**Face movements**）を下へ見ていきます。行の左が顔の動きの名前、右がその動きに当てるシェイプキーです。

1. **Avatar** タブの上の **Face view** のボタンを押します。アバターの顔だけを映すウィンドウが開くので、設定エディタと並べておきます
2. ① まばたき（`eye.eyeBlinkLeft`・`eye.eyeBlinkRight`）の右の欄を見ます
3. ② 口の開き（`jaw.jawOpen`）の右の欄を見ます
4. どれかが *Not set*（まだ選んでいない）なら、その欄を押します。シェイプキーの一覧が開きます。一覧の上でマウスを動かすと、指しているシェイプキーを動かした顔が Face view に出ます。左目を閉じるもの・右目を閉じるもの・口を開けるものを、Face view の顔を見て選びます。一覧の上の欄に文字を入れると絞り込めます。片目ずつのものが無いアバターでは、両目を閉じるものを左右の両方に選びます（片目を閉じても、両目が動きます）
5. まばたきを自分で選んだときは、手順 3 で使った **Fill from Prefab** をもう一度押します。笑った顔・怒った顔・悲しい顔のときの目にも、選んだまばたきが入ります。これをしないと、笑っている間などに目が閉じなくなります。自分で選んだシェイプキーは、そのまま残ります
6. 笑いながら目を閉じたときの目（`eye.joy.eyeBlinkLeft`・`eye.joy.eyeBlinkRight`）の右の欄も見ます。ふだんのまばたきと同じシェイプキーが入っていれば、FTG は `^ ^` の形を見つけていません。アバターにその形のシェイプキーがあれば、同じように Face view を見て選び直します。無ければそのままでかまいません

![まばたきと口の開きの行](images/first-parts.png)

画像のアバターでは、まばたきは自動で入り（シェイプキーの名前は隠しています）、口の開きは *Not set* のまま残っています。上の手順に出てこない行は、*Not set* のままでかまいません。*Not set* はエラーではなく、選んだ行だけが動きます。

行の下の小さな文字（`JawOpen で動く` など）と、青い **Perfect Sync** の印は、シェイプキーを選んだかどうかとは関係がありません。この章では気にしなくてかまいません。

ほかの動きのシェイプキーも選びたいときや、一覧の使い方を詳しく知りたいときは「[シェイプキーを自分で選ぶ](#シェイプキーを自分で選ぶ)」を見てください。選ばなくても、このまま次へ進めます。

### 5. 保存して、Unity の中で動きを見る

1. ① **Save** を押します。押すまで、選んだものはファイルに保存されません。保存すると **Save** のボタンが灰色になります（下の画像は保存した後です）
2. ② **Preview** タブを開きます
3. ③ **Avatar in scene** の欄に、Hierarchy のアバターをドラッグします
4. ④ **Start preview** を押します。ボタンが **Stop preview** に変わります
5. ⑤ **Try expressions** の「笑って目を閉じる」「口を開けて笑う」を押し、Face view の顔を見ます（シーンのアバターの顔も同じように動きます）。目が閉じ、口が開けば、そのシェイプキーは合っています
6. 「ふつうの顔」を押してから、下の **Inputs** にある `EyeClosedLeft` のスライダーを右へ動かし、アバターの左目が閉じることも見ます。`EyeClosedRight` は右目です。両目を閉じるものを左右の両方に選んだアバターでは、どちらでも両目が閉じます
7. 見終わったら **Stop preview** を押して、アバターを元に戻します

動かない所や違う動きをする所があれば、**Stop preview** を押し、**Avatar** タブで手順 4 の行のシェイプキーを選び直して、もう一度 **Save** を押します。まばたきを選び直したときは、`eye.joy`・`eye.angry`・`eye.sad` で始まるまばたきの行に、前に選んだものが残っていることがあります。残っていれば、同じものに選び直します。

![設定エディタの Preview タブ](images/first-preview.png)

**Try expressions** のボタンは、シェイプキーを選んだ動きによって数が変わります。画像より多くてもかまいません。

ここで見られるのは、選んだシェイプキーが動くことまでです。自分の顔で動くことは、手順 7 の VRChat の中で見ます。

### 6. アバターに付ける

1. FTG のウィンドウに戻り、① **Check** を押します。「Check: 指摘はありません。」と出れば次へ進みます。指摘が出たら「[Check で指摘が出た](#check-で指摘が出た)」を見てください。設定エディタで直したときは、**Save** を押してから、もう一度 **Check** を押します
2. ② **Avatar in scene** に、Hierarchy のアバターを入れます（Hierarchy でアバターを選ぶと入ります）
3. ③ **Add Settings Component** を押します。ボタンの下に「（アバターの名前）に設定のコンポーネントを付けました。」と出ます。コンポーネントは、Unity でアバターなどに付ける部品のことです

![FTG のウィンドウで Check とアバターに付ける](images/first-attach.png)

Inspector（Hierarchy で選んだものの中身を見るウィンドウ）でアバターを見ると、**Face Tracking Generator Settings** が付いています。このコンポーネントが付いたアバターにだけ、アップロードと Build & Test のときに FT が作られます。付け忘れても、エラーは出ず、顔が動かないだけです。

付けたら、Unity のメニューバーの **File** → **Save** でシーンを保存します。

### 7. VRChat で試す

VR の FT の機器で試すときは、VRChat を起動する前に VRCFaceTracking を動かしておきます。

1. アップロードのときと同じ VRChat SDK のウィンドウ（**VRChat SDK** → **Show Control Panel**）の **Builder** タブで、**Build & Test** を押します。Build & Test は、アップロードせずに、自分の PC だけでアバターを試すためのボタンです
2. VRChat を起動します。Web カメラで試すときは、VR ではなくデスクトップのモードで起動します
3. Esc キーでメニュー（Quick Menu）を開き、大きなメニュー（Main Menu）に広げます。**Avatars** の **SDK Test Avatars** にあるアバターに着替えます。前にアップロードしたアバターとは別に並びます。このアバターは自分にだけ見えます
4. デスクトップで試すとき: Main Menu の **Settings** の **Tracking & IK** で、**Enable Selfie Expression** をオンにします。Web カメラが複数あるときは、同じ所の **Current Webcam Device** で選びます
5. ワールドの鏡の前に立ち、アバターの顔を見ます
6. Web カメラ（か FT の機器）の前で、声を出さずに、目を閉じたり口を開けたりします。アバターのまばたきと口が同じように動けば、FT は動いています。声を出している間は、口は FT ではなく声に合わせて動きます
7. 口角を上げて笑ったまま、目を閉じます。手順 4 で `^ ^` の形のシェイプキーが入ったアバターでは、目がその形で閉じます。目を開けていれば、笑ってもアバターの目は開いたままです

アバターを着たときに開くメニュー（Expressions Menu。デスクトップでは R キー）の **Face Tracking** に、FT のオン・オフが入ります。最初はオンです。

- 顔が動かないときは「[顔が動かない](#顔が動かない)」を見てください
- まばたきと口は動くのに、笑って目を閉じても `^ ^` の形にならないときは「[笑って目を閉じても形が変わらない](#笑って目を閉じても形が変わらない)」を見てください

試して良ければ、いつもと同じ **Build & Publish** でアップロードします。ふだん使うアバターでも顔が動くようになります。

ここまでで、FT の最初の設定は終わりです。笑った顔や怒った顔をもっと作り込むときは、次の「仕組み」を読んでから「[表情を作る](#表情を作る)」へ進みます。

## 仕組み

この章では、カメラや機器が読んだ顔の動きが、アバターの顔に届くまでを説明します。

### できること

- デスクトップでは Web カメラ（VRChat の Selfie Expression）で、VR では FT の機器（VRCFaceTracking）で使えます。FT の機器が無くても、デスクトップの VRChat で使えます（「[デスクトップ（Selfie Expression）で使う](#デスクトップselfie-expressionで使う)」）
- [Face movement](#用語集)（まばたき、口の開き、口角など）を、トラッキング値でアバターのシェイプキーに当てます
- `joy`・`angry`・`sad` のような [State](#用語集) を作り、State から State へ移る [Transition](#用語集) とその条件（トラッキング値）を、Unity の Animator に似たグラフで書けます
- State ごとに、目や口の動きを上書きできます。涙や頬の赤らみのようなシェイプキーを、その State の間ずっと一定の量で出しておくこともできます（**Fixed face movements** の欄で設定します）
- VRChat でアバターを着たときに開くメニュー（Expressions Menu）から、State を選べるようにできます
- VR の機器とデスクトップ（VRChat の Selfie Expression）で、Transition の条件や [Curve](#用語集) を分けて書けます
- FT の設定は、アップロードと Play Mode のタイミングで自動的に作成されます。元のアバターの各設定（コントローラー、Expressions Menu、Expression Parameters）は書き換えません

### トラッキング値とシェイプキー

![トラッキング値がシェイプキーを動かすまでの流れ](images/overview.png)

VRChat は、VR の機器（VRCFaceTracking を通す）やデスクトップの Selfie Expression（Web カメラ）から、顔の各部分がどのくらい動いているかを、0〜1 の値で受け取ります。この値を[トラッキング値](#用語集)と呼びます。トラッキング値の名前は VRChat が決めていて、`EyeClosedLeft`（左目の閉じ具合）や `JawOpen`（あごの開き）など 102 個あります（VRChat の Avatar Descriptor では Tracking Keys、FTG の画面では **Key** の列がこの名前です）。たとえば左目を閉じると `EyeClosedLeft` が 1 に近づきます。

FTG は、トラッキング値を Face movement に当て、Face movement をアバターのシェイプキーに当てます。Face movement は、トラッキング値とシェイプキーの間に置く動きで、名前は利用者が付けます（`eye.eyeBlinkLeft` のように「[Region](#用語集).名前」。テンプレートには[パーフェクトシンク](#シェイプキーを自分で選ぶ)の 52 の名前で入っています）。この 2 段の対応を、2 つの設定ファイルに分けて持ちます。

- 表情の設定（`expression.jsonc`）: どのトラッキング値でどの Face movement を動かすか、どんな State があるか。アバターによらないので、別のアバターに持っていけます
- アバターの設定（`avatar.jsonc`）: Face movement ごとに、このアバターのどのシェイプキーを動かすか

![左目を閉じたときに、トラッキング値がシェイプキーに届くまでの例](images/value-flow.png)

たとえば左目を閉じて `EyeClosedLeft` が 0.9 になると、[neutral](#用語集) では、表情の設定の行「`EyeClosedLeft` → `eye.eyeBlinkLeft`」と、アバターの設定で `eye.eyeBlinkLeft` に当てたまばたきのシェイプキーを通って、そのシェイプキーが 90 動きます。`joy` に入っていて `joy` が目の [Region](#用語集) を上書きしていると、同じ `EyeClosedLeft` が `eye.joy.eyeBlinkLeft` を通り、別のシェイプキー（目を弧の形にして閉じるシェイプキーなど）が動きます。動く量は、行の [Curve](#用語集) とアバターの設定の [Scale](#用語集) で変えられます。

Face movement とシェイプキーの対応は、VRChat のネイティブ FT（アバターの Avatar Descriptor の Face Tracking の区画）の [Blendshapes Set](#用語集) として書かれます。VRChat がシェイプキーを直接動かすので、トラッキング値をパラメータで同期しません。Transition の条件に使うトラッキング値だけは、VRChat の [Forward to Animator](#用語集) で Animator に渡します。

### neutral と State

[neutral](#用語集) は最初の State で、`joy` などのほかの State に入っていないときの、ふだんの顔です。neutral では、目・口などの [Region](#用語集) ごとに、トラッキング値が Face movement を動かします。

State（`joy` など）に入ると、その State が上書きする Region だけ、動き方が替わります。たとえば `joy` で目を上書きすると、`joy` の間は、まばたきのトラッキング値で動くシェイプキーを、ふだんのまばたきとは別のもの（たとえば目を弧の形にして閉じるシェイプキー）に替えられます。上書きしない Region は、neutral のまま動きます。

声を出している間は、あご（jaw）・唇（lip）・舌（tongue）の Region の FT が止まり、VRChat のリップシンクで口が動きます。止める Region は、`expression.jsonc` の `stopWhileTalking` で決まっています。

State は [State Machine](#用語集) の中にあり、Transition の条件（「左右の口角を上げる値がどちらも 0.8 を超えたら `joy` に入る」など）で切り替わります。State Machine は複数並べられます。

### VR とデスクトップ

VR の機器とデスクトップの Selfie Expression では、同じ顔をしても値の出方が違うことがあります。FTG は、Transition・Curve・[Stop visemes](#stop-visemes) を機器ごとに書けます。書かなければ両方で同じです。詳しくは「[VR とデスクトップで分ける](#vr-とデスクトップで分ける)」にあります。

### 詳しい資料

設定ファイルの書き方や内部の振る舞いまで含めた英語の詳しいリファレンスは、リポジトリの README（https://github.com/kmnk/VRChat_FaceTrackingGenerator ）にあります。[トラッキング値](#用語集)を表情ごとに測るアプリ FT Measure（ft-measure）の使い方は、FT Measure のマニュアル（https://github.com/kmnk/ft-measure/blob/master/docs/manual-ja/README.md ）にあります。

## シェイプキーを自分で選ぶ

Fill from Prefab で自動で入らなかった動きや、別の形にしたい動きは、設定エディタの Avatar タブで、Face movement ごとにシェイプキーを選びます。

パーフェクトシンクは、ARKit（iPhone などで顔の動きを読む Apple の仕組み）が決めた 52 の名前のシェイプキーをアバターに用意して、顔を動かすやり方です。52 の名前のシェイプキーが無くても、FTG は使えます。

- Face movement の行の右の欄を押すと、検索できるシェイプキーの一覧が開きます。**Face view** を開いておくと、一覧で指しているシェイプキーを 100 にした顔が出ます
- 選ばなかった Face movement は *Not set* のままで、使われません。その数は一覧の見出し（**Face movements**）の右に出ます
- 行の下の小さな文字は、その Face movement を動かすトラッキング値です（`EyeClosedLeft で動く` など）。*Not set* の行では、シェイプキーを選ぶと何で動くようになるかを表します
- 青い **Perfect Sync** の印は、テンプレートの neutral に最初から入っているパーフェクトシンクの 52 の動きに付きます。`eye.joy.eyeBlinkLeft` のような State 用の動きや、自分で追加した動きには付きません
- **[Scale](#用語集)**（0〜1、既定は 1）で、このアバターで強すぎるシェイプキーを弱められます。表情の設定は変わらないので、他のアバターに持っていっても影響しません
- **+ Add Face Movement** で Face movement を追加できます。Region の見出しの右の **+** でも同じです
- Face movement を右クリックして **Rename…** で、2 つの設定の両方で名前を変えられます。どの State も使わない Face movement は、ゴミ箱のボタン（画像を出せないときは **Del**）で消せます
- 一覧には、顔のメッシュのマテリアルの Float と Range のプロパティもあります。State の Fixed face movements にだけ使え、シェーダーで顔を描くアバターで、State に合わせて目や口を描き替えるのに使えます。プロパティを指しても、Face view の顔は変わりません

### アバターの元のレイヤー

アバターが元から持っている、顔を動かす仕組み（FX のコントローラーのレイヤー）を、FT の間どうするか決めます。設定エディタの Avatar タブの **Layers** に、アバターのレイヤーが並びます。列のチェックを入れて **Save** を押します。

- **Stop while FT**: 手のジェスチャーで表情を変えるレイヤー。`Left Hand` と `Right Hand` という名前のレイヤーには、最初から入っています
- **Mute while FT**: 何も入力が無くても顔を動かすレイヤー（ずっとまばたきさせるレイヤーなど）。これを止めないと、FT のまぶたの上にまばたきが重なります
- Expressions Menu からだけ動かすレイヤーは、そのままでかまいません

## 表情を作る

「はじめての FT」で作った設定には、`joy`・`angry`・`sad` の 3 つの State が入っています。どの State でも、目は自分の目に合わせて開け閉めしたままで、閉じるときの形だけが替わります。`angry` と `sad` では、眉も動いたままになります。

| State | 閉じた目 | 出し続ける眉の動き |
| --- | --- | --- |
| `joy` | `eye.joy.eyeBlinkLeft`・`Right` | 無し |
| `angry` | `eye.angry.eyeBlinkLeft`・`Right` | 下げて寄せる（`brow.angry.browDownLeft`・`Right`） |
| `sad` | `eye.sad.eyeBlinkLeft`・`Right` | 内側を上げる（`brow.sad.browInnerUpLeft`・`Right`） |

表の名前は Face movement です。シェイプキーを当てると、その動きが出ます。Fill from Prefab は、`joy` の目には、目を弧の形にして閉じるシェイプキーを `笑い`・`Fcl_EYE_Joy` などの名前で探して入れます。見つからなければ、ふだんのまばたきと同じものを入れます。ほかの Face movement も、合う名前のシェイプキーが見つからなければ、自分で選ぶまで *Not set* のままか、ふだんの動きと同じものになります。

ここでは `joy` を例に、State の顔の作り方と直し方を説明します。

### State Machine のウィンドウを開く

設定エディタの **State Machine** のボタン（または `Tools/Kmnk/Face Tracking State Machine`）で、State Machine のウィンドウを開きます。オレンジの State が最初の State（neutral）です。画像では `joy` を選んでいます。

![State Machine のウィンドウ](images/state-machine.png)

### State の顔を作る

1. 設定エディタの **Face view** のボタンで、顔を映すウィンドウを開いておきます
2. 設定エディタの **Avatar** タブで、State の Face movement（`eye.joy.eyeBlinkLeft`・`eye.joy.eyeBlinkRight` など）にシェイプキーを当てます。目を弧の形にして閉じるシェイプキーなどです。Fill from Prefab が入れたものと違う形にしたいときは、ここで選び直します
3. State Machine のウィンドウのグラフで **joy** を選びます。右に State の設定が出ます。目の Region（eye）は **Override** で、行「`EyeClosedLeft` → `eye.joy.eyeBlinkLeft`」「`EyeClosedRight` → `eye.joy.eyeBlinkRight`」があります。行は「トラッキング値 → Face movement」で、`joy` の間は、左目のまばたきで `eye.joy.eyeBlinkLeft` に当てたシェイプキーが動きます（上の State Machine のウィンドウの画像では、右側の **eye** の下にある 2 行です）
   - 行を足すときは **+ Add Row** を押します。`joy` の間だけ使う Face movement を新しく使うときは、先に設定エディタの Avatar タブの **+ Add Face Movement** で `lip.joy.mouthSmileLeft` のように「Region.State.名前」で追加し、シェイプキーを当てておきます。行の Movement で選べるのは、その行の Region と同じ Region の Face movement だけです
4. State Machine のウィンドウの **Fixed face movements** には、その State の間ずっと出す Face movement を 0〜100 で並べます。テンプレートの `joy` には何も入っていません。頬の赤らみなどを出したいときは、この欄の **+ Add Face Movement** で `cheek.joy.blush` のような Face movement を足して量を決め、設定エディタの Avatar タブでシェイプキーを当てます
5. 設定エディタの **Save** を押します（保存していない変更があるときは、State Machine のウィンドウの上にも **Save** が出ます）

Region ごとに、次の 3 つから選べます。

- **Neutral**: ふだん（neutral）と同じように動きます
- **Override**: その State 用の行で動きます。**Copy from** で、別の State の行を写せます。行の Movement を **Don't move** にすると、そのトラッキング値で何も動かしません
- **Off**: その Region の neutral の動きを止めます。たとえば `joy` で口の Region（lip）を Off にすると、`joy` の間は FT で口角や唇が動かなくなります

`angry`・`sad` も同じ形で、目の Region の上書きと、眉の Fixed face movements を持ちます。

State を選ぶと、Face view にその State の顔が出ます。テンプレートの `joy` は目を閉じたときの形だけが替わるので、次の画像のように、目を開けている間はふだんと同じ顔に見えます。目を閉じた顔は「[Preview で確認する](#preview-で確認する)」の「笑って目を閉じる」で見られます。

![Face view の joy の顔](images/face-view-joy.png)

画像のアバターは、ぽんでろさんの「しなの」ちゃん（https://booth.pm/ja/items/6106863 ）です。

### Transition の条件を変える

テンプレートの Transition は、入り方の 3 つの見本になっています。

- joy: `MouthCornerPullLeft` と `MouthCornerPullRight` の両方が 0.8 を超えると入り、どちらかが 0.6 を下回ると出ます
- sad: `MouthFrownLeft` と `MouthFrownRight` で同じ形にし、値を機器ごとに分けています（VR は 0.6 で入り 0.4 で出る、デスクトップは 0.2 で入り 0.1 で出る）
- angry: Transition を持たず、Expressions Menu から選ぶだけです

値は目安です。まず下の手順で変えて試します。値の決め方に迷うときは、FT Measure で自分の顔を測る方法もあります（「[FT Measure で値の幅を見る](#ft-measure-で値の幅を見る)」）。

1. State Machine のウィンドウの右上の **Input** で、使う機器を選びます。Web カメラ（Selfie Expression）なら **Desktop**、VR の機器なら **VR** です。変えた値は、選んだ機器だけに使われます
2. Transition（State の間の線）を選びます。`joy` に入る条件を変えるなら、neutral から joy へ向かう矢印の線です。右に **Conditions** と条件の値が出ます

![Transition を選んだ State Machine のウィンドウ](images/state-machine-transition.png)

3. 条件の値（[しきい値](#用語集)）を変えます。入りにくければ下げ、入りすぎるなら上げます。入る値を下げるときは、出る条件の値（joy から neutral へ向かう線）も、それより低くします
4. **Save** を押します

1 本の Transition の条件は、すべて満たしたときに移ります（テンプレートの joy の入り方）。どれか 1 つで移る形は、同じ State の間に Transition を条件ごとに作ります（テンプレートの joy の出方）。

### Preview で確認する

1. 設定エディタの **Preview** タブの **Avatar in scene** にシーンのアバターを入れ、**Start preview** を押します
2. デスクトップの動きを見るときは、**Device** で **Selfie Expression** を選びます。**None** のままだと VR として動きます
3. スライダー（トラッキング値）を動かすと、顔と State が変わります
4. **Try expressions** は、崩れやすい表情にスライダーを合わせます。同じ所を動かす Face movement が重なると、その数がボタンの下に、警告がスライダーの下に出ます。顔が崩れて見えるときは、警告のボタンで、重なった Face movement のシェイプキーを選び直すか、使わないようにします
5. **Stop preview** でアバターを元に戻します

![Preview タブ](images/preview-tab.png)

Play Mode は要りません。アバターは書き換えません。

### Live input で自分の顔で確認する

VR の機器を持っているときは、Preview タブの **Live input** で、自分の顔でスライダーを動かせます。Web カメラ（Selfie Expression）では使えません。

1. VRChat を閉じ、VRCFaceTracking を機器と一緒に動かします
2. VRCFaceTracking の **Send Port** を、Live input の欄のポート（既定は 9000 で、VRCFaceTracking の既定と同じ）に合わせます
3. アバターの顔も動かすときは、先に **Start preview** を押しておきます
4. Live input の **Start** を押します

値が届き始めると、ボタンの下にそのことが出て、スライダーが顔に合わせて動きます。**Stop** で止めます。Send Port を変えたときは、VRChat を起動する前に戻してください。

### Build & Test で確認する

設定を変えたら、「[7. VRChat で試す](#7-vrchat-で試す)」と同じ手順でアバターをビルドし、VRChat で確認します。Transition の条件に合う顔をするとその State に入り、上書きした Region と Fixed face movements がその State の顔になることを見ます。Expressions Menu の State Machine のサブメニューでその State を選んだときにも、同じ顔になります。

## AFK のアニメーション

設定エディタの Avatar タブの **AFK animation (optional)** で、AFK（VRChat で席を外している状態）の間に再生するアニメーションのクリップを決めます。Fill from Prefab で埋まっていれば、することはありません。**Action Intro**・**Action Loop**・**Action Outro**・**FX Intro**・**FX Loop**・**FX Outro** の 6 つの枠があります。

- **Fill from Prefab** は、空いている枠をアバター自身の AFK のレイヤーのクリップで埋めます
- **Action Loop** と **FX Loop** の 2 つがあれば AFK が作成され、AFK のトグルも Expressions Menu に入ります。Intro と Outro は空なら飛ばします
- AFK が要らないときは、Loop の枠を空にします

## デスクトップ（Selfie Expression）で使う

Selfie Expression は、PC の Web カメラで顔の動きを読む VRChat の機能です。VR の機器が無くても、デスクトップのモードで FTG の表情を動かせます。読んだ値は、VR の機器と同じく、アバターのネイティブ FT に届きます。

### 有効にする

1. VRChat をデスクトップのモードで起動します
2. Main Menu の **Settings** の **Tracking & IK** で、**Enable Selfie Expression** をオンにします（「[はじめての FT](#はじめての-ft顔を動かすまで)」の手順 7 と同じです）
3. 同じ所で、使う Web カメラ（**Current Webcam Device**）と読み取りの品質（**Selfie Expression Quality Level**）を選べます。重いときは品質を下げます

Web カメラの映像は PC の中で処理され、VRChat には送られません。

### 動くものと動かないもの

VRChat は、Selfie Expression がどのトラッキング値を送るかを公開していません。作者が 2026-11-16 にデスクトップで FT Measure で測った記録では、次のようでした。

- まばたき・眉・口の開き・口角・唇のトラッキング値は、表情に合わせて動きました
- 舌のトラッキング値は届きませんでした
- 目線のトラッキング値は 0 のままでした。目線は、アバターの Eye Look の設定で動きます
- 頬を膨らませるトラッキング値は、ほとんど動きませんでした

### State に入りにくいとき

笑っても `joy` に入らないときを例に説明します。テンプレートの `joy` は、左右の口角の値がどちらも 0.8 を超えると入ります。Web カメラでは、笑っても 0.8 まで届かないことがあります。

1. 設定エディタの **State Machine** のボタンで、State Machine のウィンドウを開きます
2. 右上の **Input** を **Desktop** にします
3. グラフで、neutral から joy へ向かう矢印の線を押します
4. 右の **Conditions** の 2 つの 0.8 を、少し下げます（0.7 など）
5. 0.6 以下まで下げるときは、joy から neutral へ向かう 2 本の線の 0.6 も、入る値より低くします
6. **Save** を押し、「[7. VRChat で試す](#7-vrchat-で試す)」と同じ手順でもう一度試します

ふつうに話しているだけで `joy` に入るようになったら、下げすぎです。FT Measure でデスクトップの値を測ると、表情ごとの値の幅を見て値を決められます（「[FT Measure で値の幅を見る](#ft-measure-で値の幅を見る)」）。

## VR とデスクトップで分ける

VR の機器とデスクトップの Selfie Expression では、同じ顔でも動くトラッキング値の幅が違うことがあります。FTG では、次を機器ごとに書けます。

- Transition（条件にするトラッキング値と、比べる値）
- 行の [Curve](#用語集)
- State の Stop visemes

State の一覧、Expressions Menu、行のトラッキング値と Face movement、Fixed face movements は、両方の機器で共有します。

### 機器を切り替えて書く

1. State Machine のウィンドウの右上の **Input** で、書く機器（**VR** か **Desktop**）を選びます。ツールバーの下の帯に、どちらを書いているかが出ます

![Input を Desktop にした State Machine のウィンドウ](images/state-machine-desktop.png)

2. グラフには、その機器の Transition が出ます。Transition を追加したり条件を変えたりすると、その機器だけが変わります
3. 両方の機器で共通の Transition を変えると、その Transition は 2 つに分かれ、もう片方の機器は元のまま残ります

Preview タブの **Device** で機器を選ぶと、Preview はその機器の Transition と Curve で動きます。**Selfie Expression** と **Desktop (records)** はデスクトップとして、ほかの機器と **None** は VR として動きます。Live input の間は、**Device** の選択によらず VR として動きます。

### FT Measure で値の幅を見る

FT Measure は、利用者の顔で表情ごとにトラッキング値を測り、記録のファイル（`.jsonl`）に書くアプリです。記録を FTG に読ませると、どのトラッキング値がどのくらい動くかを見て、Transition のトラッキング値としきい値を選べます。記録は参考に見るだけで、FTG の出力は変わりません。FT Measure を使わなくても、FTG は使えます。

測り方は FT Measure のマニュアル（https://github.com/kmnk/ft-measure/blob/master/docs/manual-ja/README.md ）にあります。測った後は次のとおり読ませます。

1. 設定エディタの **Devices** タブで、**Add VR recording** か **Add Desktop recording** を押し、記録のファイルを選びます。`avatar.jsonc` の隣の `Measurements/` に写されます。**Save** を押すと、設定に登録されます

![記録が無いときの Devices タブ](images/devices-tab.png)

2. **Recorded faces** で、測った顔（**Face**）を選ぶと、トラッキング値ごとに、**真顔**・**真顔で喋る**・**笑顔で喋る**・その顔（列の見出しは顔の id）での値の幅が出ます。真顔より大きく動くトラッキング値が上に並び、ほとんど動かないトラッキング値は薄く出ます

![記録を読ませた Devices タブ（VR の記録、mouth_smile の顔）](images/devices-recorded.png)

画像の記録は、作者が 2026-11-16 に VR の機器とデスクトップで測ったものです。この記録では、`MouthCornerPullLeft` は、真顔で喋ると 0.57 まで、笑顔（mouth_smile）では 1.00 です。しきい値をこの間（0.8 など）にすると、真顔で喋っても入らず、笑うと入ります。

3. Preview タブの **Device** に **VR (records)** と **Desktop (records)** が出ます。選ぶと、スライダーの下にその機器の値の幅が出ます。幅の外では黄色、機器が送らないトラッキング値はオレンジです

![Device を VR (records) にした Preview タブ](images/preview-records.png)

画像では、**Avatar in scene** の欄のアバターの名前を隠しています。

## State Machine の詳しい設定

### State と Transition を追加する

- State Machine のウィンドウのグラフの空いた所を右クリックして、State を追加します
- State を右クリックして **Make Transition** を選び、行き先の State を押すと、Transition ができます。**Set as Default** で最初の State にし、**Delete State** で消します
- State をドラッグして動かせます。マウスホイールで拡大・縮小、**Frame All** で全体を出します。**F** は、選んだ State を中央に出します（何も選んでいなければ全体を出します）

### Expressions Menu から選べる State

State の **Selectable from menu** を入れると、Expressions Menu の State Machine のサブメニューに、その State のトグルが出ます。Expressions Menu で選んでいる間は Transition が動かず、トグルを切ると最初の State に戻ります。

### Stop visemes

State の **Stop visemes** を入れると、その State の間は、話しても声に合わせて口が動かなくなります（VRChat のリップシンクを止めます）。口の形を決めた State（舌を出すなど）で使います。アバターの Avatar Descriptor の Lip Sync が Viseme Blend Shape か Viseme Blend Shape Face Tracking のときに使えます。

### Curve

行の **Curve** は、トラッキング値（横）に対して、Face movement をどのくらい動かすか（縦）を決める曲線です。押すと Unity の曲線のウィンドウで編集できます。曲線の一番高い所が、その行で動かす最大の量になります。

Curve の行は、VRChat の Parameter Behavior で動かします。数が多いと VRChat の上限を超えるので、State Machine のウィンドウで State を選び、右側の一番下の **Face tracking cost** を見てください。VRChat の上限を超えると赤で出ます。黄色は、VRChat のパフォーマンスランク（アバターの重さの評価）の一番良い Excellent の範囲を超えたという意味で、FT は動きます。

### 別の State Machine を並べる

State Machine は複数並べられます。たとえば表情の `Emotion` とは別に、頬の State Machine `Cheek` を作り、Expressions Menu から選べる State `blush`（頬の赤らみ）と `pale`（青ざめた顔）を置くと、どの表情とも組み合わせられます。State Machine のウィンドウの左上の一覧で、**New State Machine…** を選んで作ります。名前に使えるのは、英字・数字・`_` です。2 つの State Machine が同じ Region を上書きしないようにしてください（**Check** が指摘します）。

## 画面ごとの説明

### FTG のウィンドウ

`Tools/Kmnk/Face Tracking Generator`。

| 名前 | 何をするか |
| --- | --- |
| Settings file | 使う設定（`avatar.jsonc`）。プロジェクトごとに最後に選んだものを覚えます |
| Avatar name | **Create** で作成される設定の名前。プロジェクトごとに覚えます |
| Manual | このマニュアルを開きます |
| Help | 説明を日本語・英語・非表示に切り替えます |
| Create | 入れた名前で、テンプレートから設定を作成します |
| Create from Folder… | **Share** で書き出したフォルダの表情の設定から、設定を作成します |
| Open Settings Editor | 設定エディタを開きます |
| Check | 保存した設定と、生成された FX のコントローラーを確認します |
| Avatar in scene | Settings Component を付けるアバター |
| Add Settings Component | アバターに Settings Component を付けます |
| Advanced: Generate files, Scenario check | 開くと、下の 2 つが出ます |
| Generate（Advanced） | アバターを書き換えずに、生成されたコントローラーと Prefab Variant を `Assets/FaceTrackingGeneratorOutput/<名前>/` に書きます |
| Scenario check (Play Mode)（Advanced） | FTG を開発するときの確認に使う機能です。ふだんは使いません。**scenario .txt** にシナリオのファイルを選び、**Run scenario on the generated prefab** で顔を動かして記録します |

### 設定エディタ

`Tools/Kmnk/Face Tracking Settings Editor`（ウィンドウのタイトルは **FT Settings Editor**）。上の行に **Settings file**・**Reload**・**Save**・**Share**、その下に **Face view** と **State Machine** のボタンがあります。

| 名前 | 何をするか |
| --- | --- |
| Reload | 設定をファイルから読み直します |
| Discard | 保存していない変更があるときに別の設定を開くと出る確認のウィンドウのボタン。変更を捨てます |
| Save | 設定を保存します。保存すると、設定ファイルの `//` のコメントは消えます |
| Unsaved changes | 保存していない変更があるときに出ます（State Machine のウィンドウにも出ます） |
| Share | **Export expression…** で表情の設定をフォルダに書き出し、**Import expression…** でフォルダから読み込みます。アバターの設定は書き出しも上書きもしません。保存していない変更があるときは選べないので、先に **Save** を押します |
| Resume | VRChat SDK のビルドが失敗して止まったままのときに、ウィンドウを再開します |

#### Avatar タブ

| 名前 | 何をするか |
| --- | --- |
| Prefab | FT のコントローラーを生成する対象の、アバターのプレハブ（`.prefab` のファイル）。Hierarchy のアバターを入れると、元のプレハブが入ります。プレハブから外したアバターや、FBX などのモデルのファイルから置いたアバターは入りません |
| Fill from Prefab | プレハブから、顔のメッシュ・Expressions Menu・同じ名前のシェイプキー（まばたき・口角・`joy` の目は、`vrc.blink_left`・`まばたき`・`笑い` のような、多くのアバターに共通の名前も探します）を埋め、空いている AFK のアニメーションの枠をアバター自身の AFK のレイヤーのクリップで埋めます |
| Face mesh | 顔のメッシュ |
| Face movements | Face movement の一覧の見出し。右に、シェイプキーを選んだ数と Not set の数が出ます |
| Movement / Blendshape / Property / Scale | 一覧の列。Face movement、当てるシェイプキーかマテリアルのプロパティ（列の見出しは **Blendshape / Property**）、このアバターでの量の補正 |
| Menu | FT と AFK のトグルを入れる Expressions Menu。アバターの Expressions Menu か、そのサブメニューを選びます。空なら、アバターの Expressions Menu の一番上の階層に入ります。アバターに Expressions Menu が無いと、トグルと State Machine のサブメニューは入りません（**Check** が指摘します）。入れる先のメニューの項目がいっぱいのときも、サブメニューやトグルが入らないことがあります（Console に `notice: menu:` で始まる文が出ます）。空きのあるサブメニューを選んでください |
| FT toggle name / AFK toggle name | Expressions Menu に入れる FT と AFK のトグルの名前 |
| Submenu name (optional) | トグルと State Machine のサブメニューを入れるサブメニューの名前。テンプレートの既定は `Face Tracking`。空にすると、アバターの Expressions Menu の直下に並び、元の項目と混ざります |
| AFK animation (optional) | AFK の間に再生するクリップ。**Action Intro**・**Action Loop**・**Action Outro**・**FX Intro**・**FX Loop**・**FX Outro** の 6 つで、Loop の 2 つだけが必須です |
| Not set | シェイプキーを選んでいない Face movement |
| (not in mesh) / (not in materials) | 選んだシェイプキーやプロパティが、アバターに見つからないときに赤く出ます。選び直してください |
| 行の下の「〜 で動く」「固定」 | その Face movement を動かすトラッキング値。State の間だけ動くものには「（Emotion が joy のとき）」のように State が付き、Fixed face movements で出すものは「固定」と出ます。Not set の行にも出ます |
| Perfect Sync | テンプレートの neutral に最初から入っているパーフェクトシンクの動きに付く印。neutral から外した動きには付きません |
| unused | どの State も使わない Face movement に付く印 |
| Scale | このアバターで Face movement を動かす量の補正（0〜1） |
| + Add Face Movement | Face movement を追加します。開く小さなウィンドウ（見出しは **New face movement**）の **Name** に `Region.名前` を入れ、**Add** で追加し、**Cancel** でやめます |
| ゴミ箱 / Del | どの State も使わない Face movement を消します（ゴミ箱の絵を出せないときは Del と出ます） |
| Rename… | Face movement の名前を、2 つの設定の両方で変えます。開く小さなウィンドウは **Rename face movement** で、**Rename** で決めます。表情の設定の行で使っているものは、Region（最初の `.` の前）を変えられません |
| Layers | アバターの元のレイヤーの一覧。上の欄で、一覧に出すコントローラー（**FX**・**Gesture**・**Action**）を選びます。列は **Layer**（レイヤーの名前）と、Stop while FT・Mute while FT・**Remove**（FT の設定を作るときに、アバターからそのレイヤーを消す。元のコントローラーは変わりません）です |
| Stop while FT / Mute while FT | FT の間、アバターの元のレイヤーを新しく表情を出し始めないようにします（Stop while FT）・丸ごと止めます（Mute while FT。FX だけ） |

#### Preview タブ

| 名前 | 何をするか |
| --- | --- |
| Avatar in scene | 顔を試すアバター。Hierarchy から入れます |
| Start preview / Stop preview | シーンのアバターで顔を試します。止めると元に戻ります |
| Device | スライダーの下に値の幅を出す機器。選んだ機器で、Preview が VR とデスクトップのどちらの Transition と Curve で動くかも決まります。**None** は値の幅を出さず、VR として動きます |
| Menu | Expressions Menu で State を選んだときの顔を試します |
| Inputs | トラッキング値のスライダーの見出し |
| Reset | スライダーを 0 に戻します |
| Try expressions | 崩れやすい表情にスライダーを合わせます。ボタンは **ふつうの顔**・**笑って目を閉じる**・**口を開けて笑う**・**口を大きく開ける**・**目を見開く**・**横を見る**のうち、表情の設定で使っている動きに合うものだけが出ます（Help が日本語でないときは英語の名前） |
| 重なり | 同じ所を動かす Face movement が重なった数。スライダーの下の警告の「〜 を選び直す」でシェイプキーを選び直し、「〜 を使わない」でシェイプキーの割り当てを外します |
| Weights | 各シェイプキーを何が動かしているかを出します。**Amount** の列がその量、**Source** の列が動かしているもの（トラッキング値か State の Fixed face movements）です |
| Live input（Start / Stop） | VRCFaceTracking の値でスライダーを動かします。**Port** は受けるポート |

#### Devices タブ

| 名前 | 何をするか |
| --- | --- |
| Recordings | 記録の見出し。記録が無いときは、記録で何が分かるかが出ます |
| Add VR recording / Add Desktop recording | FT Measure の記録を `Measurements/` に写します。**Save** で設定に登録されます。右の **×** で外します |
| Recorded faces | 測った顔ごとの、トラッキング値の幅 |
| Face | 見る顔 |
| VR / Desktop | 見る記録の機器。State Machine のウィンドウの Input と一緒に切り替わります |

### State Machine のウィンドウ

`Tools/Kmnk/Face Tracking State Machine`（ウィンドウのタイトルは **FT State Machine**）。

| 名前 | 何をするか |
| --- | --- |
| 左上の一覧 | 表示する State Machine。**New State Machine…**・**Rename "<名前>"…**・**Delete "<名前>"…**。名前を入れる小さなウィンドウ（見出しは **New state machine** か **Rename state machine**）は **OK** で決めます |
| Save | 設定を保存します。保存していない変更があるときに出ます |
| × | 行や条件を消します |
| + State Machine | State Machine が 1 つも無いときに、State Machine を作成します |
| + State | State を追加します。グラフの空いた所の右クリックの **Create State** でも追加できます |
| Input | 書く機器（VR か Desktop） |
| Frame All | グラフ全体を表示します。**F** キーは、選んだ State を中央に出し、何も選んでいなければ全体を表示します |
| State | 選んだ State の名前。書き換えられます。最初の State には **(default)** と出ます |
| Selectable from menu | Expressions Menu から選べる State にします |
| Stop visemes | State の間、声に合わせて口を動かしません（リップシンクを止めます） |
| Regions | State の Region ごとの設定の見出し |
| Neutral / Override / Off | Region を neutral のまま・上書き・止める |
| + Add Row | 上書きする Region に行を追加します。追加できるトラッキング値が無いときは **(every key is written)** と出ます |
| Add Key・Remove Key | 最初の State で、Region の見出しを右クリックすると出ます。先のメニューでトラッキング値を選び、追加・削除します |
| Don't move | その行のトラッキング値で何も動かしません |
| Copy from / Copy | 写す元の State を選び、**Copy** で行を写します |
| Key / Movement / Curve | 行の列。トラッキング値の名前、動かす Face movement、Curve。Movement の選択肢の **New face movement…** と、Fixed face movements の **+ Add Face Movement** のメニューの **New face movement…** は、Face movement を追加する小さなウィンドウ（見出しは New face movement）を開きます |
| Curve | 行の Curve |
| Fixed face movements | State の間ずっと出す Face movement（0〜100） |
| Make Transition / Set as Default / Delete State | State の右クリックのメニュー |
| Duration | 選んだ Transition の移り変わりの秒数 |
| Transition | 選んだ Transition（どこからどこへ） |
| Conditions | 選んだ Transition の条件。**+ Add Condition** で条件を追加します |
| Remove Transition | 選んだ Transition を消します |
| Face tracking cost | State を選ぶと、右側の一番下に出ます。この設定から生成されるものの数と、パフォーマンスランク。**Parameter Behaviors**（VRChat の上限 128）、**Expression instructions**（上限 2048）、**Face Tracking Operations**（2000 を超えると Excellent でなくなる） |
| Open Settings Editor | 設定が開かれていないときに、設定エディタを開きます |

### Face view

`Tools/Kmnk/Face Tracking Face View`（ウィンドウのタイトルは **FT Face View**）。プレハブの顔を、シーンとは別に表示します。シェイプキーの一覧を動かす間は、そのシェイプキーを 100 にした顔、Preview の間は Preview の顔が出ます。ドラッグで顔を回せます。**Height** で見る高さを変え、**Reset view** で向きを戻します。

### Settings Component

アバターに付く **Face Tracking Generator Settings**。Inspector に使う設定のファイルが出て、設定エディタで開けます。右上の **?** は、このマニュアルの GitHub のページを開きます。

## 用語集

| 言葉 | 意味 |
| --- | --- |
| トラッキング値 | VRChat が FT の入力から受け取る、顔の各部分の動きの量（0〜1）。`EyeClosedLeft`・`JawOpen` などの名前があり、画面では **Key** の列に出ます |
| Face movement | 表情の設定の中の動きの名前。`eye.eyeBlinkLeft` のように「Region.名前」。アバターの設定で、シェイプキーに当てます |
| Region | 目（eye）・口（lip）など、State が上書きする単位 |
| neutral | 最初の State。ほかの State に入っていないときの、Region ごとの動き |
| State | `joy` などの、顔の切り替え先。Region の上書きと、Fixed face movements を持ちます |
| State Machine | State と Transition のまとまり。複数並べられます |
| Transition | State から State への切り替え。トラッキング値の条件を持ちます |
| しきい値 | Transition の条件で、トラッキング値と比べる値 |
| Curve | トラッキング値に対する、Face movement を動かす量の曲線。一番高い所が最大の量（0〜1） |
| Scale | アバターごとの、Face movement を動かす量の補正 |
| Blendshapes Set | VRChat のネイティブ FT の、シェイプキーの組。FTG は Region と State ごとに生成します |
| Forward to Animator | トラッキング値を Animator のパラメータに渡す VRChat の機能。FTG は Transition の条件に使うトラッキング値だけを渡します |
| Forwarded Parameters | Forward to Animator で渡すパラメータの数。10 を超えると Excellent でなくなります |
| Excellent | VRChat のパフォーマンスランク（アバターの重さの評価）の一番良いランク |
| シェイプキー | アバターの顔などの形を変える仕組み。Unity と FTG の画面では Blendshape と出ます |
| プレハブ | アバターなどをまとめたファイル（`.prefab`） |
| Hierarchy / Project / Inspector | Unity のウィンドウ。シーンに置いたものの一覧 / プロジェクトのファイルの一覧 / 選んだものの中身 |
| Expressions Menu | VRChat でアバターを着たときに開くメニュー |

## 動作環境

- Unity 2022.3（VRChat の推奨バージョン）
- VRChat SDK - Avatars 3.10.6 以上
- NDMF 1.14.7 以上 2.0.0 未満（FTG と一緒に入ります）
- PC 版の VRChat。Android（Quest）版の VRChat では確認していません
- デスクトップで使うときは、Web カメラ。VRChat の Selfie Expression で顔の動きを読みます（VRC+ は要りません）
- VR の機器で使うときは、VRChat のネイティブ FT に値を送る VRCFaceTracking（Steam 版の 2026-11-02 の更新「Avalonia Update」以降。Steam 版は自動で更新されます）

## 入れ方

FTG は VPM のパッケージです。VCC か ALCOM で入れます。VCC で押す所は「[1. FTG を入れる](#1-ftg-を入れる)」にあります。

1. NDMF のリポジトリを追加します: `https://vpm.nadena.dev/vpm.json`
   このリポジトリは Modular Avatar も配っていますが、FTG に要るのは NDMF だけです（Modular Avatar が入ったプロジェクトでも使えます）
2. FTG のリポジトリを追加します: `https://kmnk.github.io/vpm-repos/index.json`
3. Unity でプロジェクトを閉じてから、パッケージの一覧で **Face Tracking Generator** を追加します
4. Unity でプロジェクトを開き、メニューバーの `Tools/Kmnk/Face Tracking Generator` を開きます

![FTG のウィンドウ](images/generator-window.png)

リポジトリを追加できないときは、「[付録: zip から入れる](#付録-zip-から入れる)」を見てください。

## 更新と削除

### 更新のしかた

Unity でプロジェクトを閉じ、VCC か ALCOM のパッケージの一覧で、新しいバージョンを選びます。**Create** で作成された設定（`Assets/Kmnk/FaceTrackingGenerator/Settings/`）はパッケージの外にあるので残ります。`Packages/dev.kmnk.face-tracking-generator/` の中に自分のファイルを置かないでください。更新で消えます。

### 消し方

1. Hierarchy でアバターを選び、Inspector の **Face Tracking Generator Settings** の名前を右クリックして **Remove Component** を選びます
2. Unity でプロジェクトを閉じ、パッケージの一覧から Face Tracking Generator を外します
3. 要らなければ、`Assets/FaceTrackingGeneratorOutput/` と `Assets/Kmnk/FaceTrackingGenerator/Settings/` を消します

## 困ったとき

### 顔が動かない

「はじめての FT」の後に動かないときは、上から順に見てください。

1. 着ているアバターが、**SDK Test Avatars** にあるものか。前にアップロードしたアバターは、アップロードし直すまで変わりません
2. Expressions Menu の **Face Tracking** で、FT がオンになっているか
3. デスクトップでは、Main Menu の **Settings** の **Tracking & IK** で **Enable Selfie Expression** がオンか。使う Web カメラが選ばれているか。VR の機器では、VRCFaceTracking が動いているか。FT の入力が無い間は、アバターの元の表情に戻ります
4. Unity のアバターの Inspector に、**Face Tracking Generator Settings** が付いているか（「[6. アバターに付ける](#6-アバターに付ける)」）
5. 設定エディタの Avatar タブで、まばたきと口の開きが *Not set* のままになっていないか。**Save** を押したか（「[4. まばたきと口の開きを確かめる](#4-まばたきと口の開きを確かめる)」）

Unity で直したときは、もう一度 **Build & Test** を押し、アバターに着替え直します。

それでも動かないときは、次を見てください。

- 笑ったときなどに目が閉じなくなるとき: 設定エディタの Avatar タブで、`eye.joy.eyeBlinkLeft`・`Right`（`angry`・`sad` も同じ）が *Not set* になっていないか見ます。なっていれば **Fill from Prefab** を押し、**Save** を押します
- 口だけが動かないとき: 声を出している間は、口は FT ではなく声に合わせて動きます。マイクに音が入っていないかも見てください
- VRCFaceTracking が古い（Steam 版の 2026-11-02 の更新「Avalonia Update」より前）と、値をアバターのパラメータとして送るので、FTG は読めません。VRCFaceTracking を更新してください
- アバターの Avatar Descriptor の Face Tracking に既に値があると、FTG はその値を残し、FTG の値を書きません（FTG のウィンドウの **Check** が指摘します）。FTG の値で上書きするには、`Assets/Kmnk/FaceTrackingGenerator/Settings/<名前>/avatar.jsonc` をメモ帳などで開き、`"overwriteFaceTracking": false` の `false` を `true` に書き換えて保存し、設定エディタの **Reload** を押します

### 笑って目を閉じても形が変わらない

1. 設定エディタの Avatar タブで、`eye.joy.eyeBlinkLeft`・`eye.joy.eyeBlinkRight` に、`^ ^` の形のシェイプキーが入っているか見ます。ふだんのまばたきと同じものが入っていれば選び直し、**Save** を押します。アバターにこの形のシェイプキーが無ければ、形は変わりません
2. Preview タブの「笑って目を閉じる」で、`^ ^` の形になるか見ます
3. Preview ではなるのに VRChat でならないときは、笑ったときの値が、`joy` に入る値まで届いていないことがあります。「[State に入りにくいとき](#state-に入りにくいとき)」のとおりに値を下げます

### Check で指摘が出た

指摘には、英語で出るものと、そのままにしてよいものがあります。

| 指摘 | どうするか |
| --- | --- |
| `layer 'Left Hand' is not in FX`（`Right Hand` も同じ） | そのままで FT は作られます。消したいときは、設定エディタの Avatar タブの **Layers** で、その行の **Stop while FT** のチェックを外します |
| `left/right:` で始まり `has no right side` で終わる | 左だけシェイプキーを選んでいます。右の行にも選びます |
| Face Tracking に、既に設定があります | 「[顔が動かない](#顔が動かない)」の最後の項目を見てください |

表に無い指摘が出たときは、指摘の文にある名前（`eye.eyeBlinkLeft` など）の行を、設定エディタで見直してください。直し方が分からなければ、「[問い合わせ](#問い合わせ)」から指摘の文を添えて知らせてください。

### まばたきが重なる

- neutral がまぶたを動かす（`EyeClosedLeft` か `EyeClosedRight` を使う）と、生成したアバターの Eye Look の Eyelids Type は自動で Face Tracking になり、Eye Look のまぶたは FT のまぶたに重なりません。ここですることはありません
- アバターの元のレイヤーに、ずっとまばたきさせるレイヤーがあると、FT のまぶたの上に重なります。Avatar タブでそのレイヤーを **Mute while FT** にしてください

### Excellent でなくなる

Excellent は、VRChat のパフォーマンスランク（アバターの重さの評価）の一番良いランクです。Excellent でなくても FT は動きます。

- Transition の条件に使うトラッキング値が 10 を超えると、[Forwarded Parameters](#用語集) で Excellent でなくなります。条件に使うトラッキング値の種類を減らしてください
- 1 つの行でも VR とデスクトップで Curve を分けると、すべての Blendshapes Set が VR 用とデスクトップ用に分かれ、Blendshapes Set の数が 2 倍になります。Face Tracking Operations も増えるので、**Face tracking cost** を見てください

### 目線が動かない

目のボーンで目線を動かすアバターでは、`avatar.jsonc` の `"eyeGazeMode"` の `"FaceTracking"` を、`"Both"`（シェイプキーとボーンの両方）か `"BoneRotation"`（ボーンだけ）に書き換えて保存し、設定エディタの **Reload** を押します。

### ウィンドウが止まったまま

- VRChat SDK がビルドしている間、設定エディタ・Face view・State Machine のウィンドウは止まります。ビルドが失敗して止まったままのときは **Resume** を押してください

### NDMF の Manual Bake で FT が無い

- NDMF の Manual Bake では、FTG はエラーで止まり、FT の設定が作成されません。Play Mode かアップロードで確認してください

### Live input の後に VRChat で顔が動かない

- Live input のために VRCFaceTracking の Send Port を変えたときは、VRChat を起動する前に戻してください

## 問い合わせとライセンス

### 問い合わせ

不具合の報告と問い合わせは、BOOTH のメッセージか、GitHub の Issues（https://github.com/kmnk/VRChat_FaceTrackingGenerator/issues ）で受けます。返事ができないこともあります。

次のことには対応しません。

- アバターごとの設定を作ること、シェイプキーの割り当ての代行
- 他の表情の改変のツールと組み合わせたときの振る舞い
- VRCFaceTracking と FT の機器の設定
- 2026-11-02 の「Avalonia Update」より前の VRCFaceTracking、Unity 2022.3 以外、Android 版の VRChat

### ライセンスと無保証

FTG は MIT ライセンスです（パッケージの `LICENSE.txt`）。無保証で、作者は使ったことで生じた損害の責任を負いません。使うかどうかは、ご自身の判断と責任でお願いします。

## 付録: zip から入れる

VCC か ALCOM に FTG のリポジトリを追加できないときは、zip から入れられます。NDMF も要るので、先に NDMF のリポジトリ（`https://vpm.nadena.dev/vpm.json`）を追加しておきます。zip は、GitHub の Releases（https://github.com/kmnk/VRChat_FaceTrackingGenerator/releases ）にあります。

1. `dev.kmnk.face-tracking-generator-<バージョン>.zip` を、消さずに置いておけるフォルダに展開します（`package.json` がフォルダの直下に来ます）
2. VCC の **Settings** の **Packages** にある **User Packages** の **Add** で、展開したフォルダを選びます
3. アバターのプロジェクトの **Manage Project** で **Face Tracking Generator** を追加します

この入れ方では、新しいバージョンが出ても一覧から更新できません。新しいバージョンの zip を展開し、User Packages を新しいフォルダに替えてください。消し方は VCC で入れたときと同じです。
