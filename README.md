# money-app — お金の管理アプリ

支出記録と返済シミュレーションの Web API。ASP.NET Core の学習として個人で開発している。

## 何を作るか

- **支出記録**：支出の登録・一覧・編集・削除（日付／金額／カテゴリ／メモ）
- **月次集計**：月ごとのカテゴリ別合計・総支出
- **返済シミュレーション**：元金・年利・月返済額から完済月・総利息・総支払額を計算
- **認証**：ユーザー登録・ログイン（JWT）

サンプルデータはすべて架空のものを使う。実データ（借入の実額など）はリポジトリに入れない。

## 技術構成

| 要素 | 選定 |
|---|---|
| バックエンド | ASP.NET Core（.NET 8）Web API |
| データ | Entity Framework Core＋PostgreSQL |
| 仕様 | OpenAPI／Swagger |
| 認証 | JWT |
| テスト | xUnit（集計・返済計算の単体テストを中心に） |
| 運用 | Docker化、GitHub Actions で CI（ビルド＋テスト） |
| フロント | React＋TypeScript を薄く（v2） |

選定理由：ASP.NET Core（Web API）の設計から実装、テスト、運用までを一通り手を動かして学ぶため。テーマは、日常的に使うお金の管理にした。

## リポジトリ構成（予定）

```
money-app/
├── src/
│   └── MoneyApp.Api/            # ASP.NET Core Web API
├── tests/
│   └── MoneyApp.Api.Tests/      # xUnit
├── docs/                        # 設計メモ
├── .github/workflows/ci.yml     # ビルド＋テスト
├── Dockerfile
├── docker-compose.yml           # API＋PostgreSQL（開発用）
├── .gitignore
└── README.md
```

## 起動方法（雛形生成後に有効）

前提：.NET SDK 8、Docker／docker-compose（DB と一緒に動かす場合）。

```bash
dotnet build
dotnet test
docker compose up   # API と PostgreSQL を起動
```

接続文字列や JWT 署名鍵などの秘密情報は環境変数か `.env`（Git 管理外）で渡し、コミットしない。

## 進め方

1. README に「何を作るか・構成図・技術選定の理由」を先に書く
2. 作業は Issue に切り、機能ごとにブランチ→Pull Request→セルフレビュー→マージ
3. こまめにコミットする

詳細設計は `docs/` 配下の設計メモを参照。
