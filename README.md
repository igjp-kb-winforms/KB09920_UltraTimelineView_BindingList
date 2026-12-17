# UltraTimelineView – BindingListのデータをバインドしたサンプル

UltraTimelineView に、`BindingList` のデータをバインドするサンプルです。
予定 (`MyAppointment`) とオーナー (`MyOwner`) を `BindingList` で用意して、`UltraCalendarInfo` の `DataBindingsForAppointments` と `DataBindingsForOwners` の `DataSource` に設定し、各プロパティ名をメンバーとして指定します。

詳しい解説は、KB 記事「[UltraTimelineView – BindingListのデータをバインドしたサンプル](https://kb.jp.infragistics.com/?p=9920)」を参照してください。

## ポイント

- [Form1.cs](KB9920_UltraTimelineView_BindingList_WinFormsApp1/Form1.cs): `BindingList<MyAppointment>` と `BindingList<MyOwner>` を作り、`DataBindingsForAppointments` と `DataBindingsForOwners` にバインドしています。
- [Data/MyAppointment.cs](KB9920_UltraTimelineView_BindingList_WinFormsApp1/Data/MyAppointment.cs)、[Data/MyOwner.cs](KB9920_UltraTimelineView_BindingList_WinFormsApp1/Data/MyOwner.cs): バインドするデータのクラスです。

## 実行方法

Visual Studio でソリューション `KB9920_UltraTimelineView_BindingList_WinFormsApp1.sln` を開いて実行してください。
ターゲットフレームワークは net6.0-windows で、NuGet パッケージ `Infragistics.WinForms.Schedule` 22.2.16 を使います。パッケージの復元には、Infragistics の NuGet フィードが必要です。
`dotnet build` でビルドできることを確認しています。

## ライセンス

このリポジトリは Unlicense で公開されています。詳細は [LICENSE](LICENSE) を参照してください。
