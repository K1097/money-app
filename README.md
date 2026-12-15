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

## 起動方法

前提：.NET SDK 8、PostgreSQL（または Docker／docker compose）。

必要な環境変数：

| 変数 | 内容 |
|---|---|
| `Jwt__Key` | JWT 署名鍵（32 文字以上。未設定だと起動時にエラー） |
| `ConnectionStrings__Default` | PostgreSQL の接続文字列 |

```bash
dotnet build
dotnet test

# ローカルで直接起動
export Jwt__Key="<32文字以上のローカル用の値>"
export ConnectionStrings__Default="Host=localhost;Port=5432;Database=moneyapp;Username=moneyapp;Password=<パスワード>"
dotnet run --project src/MoneyApp.Api

# API と PostgreSQL を一緒に起動（http://localhost:8080）
cp .env.example .env   # 中の POSTGRES_PASSWORD を自分の値に書き換える
docker compose up --build
```

`docker-compose.yml` の `Jwt__Key` はローカル開発専用のダミー値。本番では環境ごとに別の値を設定する。秘密情報は環境変数か `.env`（Git 管理外）で渡し、コミットしない。DB パスワードは `.env` の `POSTGRES_PASSWORD` が必須（未設定だと起動しない）。Development 環境では `/swagger` で API を試せる。

## API 一覧（要約）

ベースパスは `/api/v1`。`/auth/*` 以外は JWT が必要。

| メソッド | パス | 概要 |
|---|---|---|
| POST | `/auth/register`, `/auth/login` | 登録／ログイン（JWT 発行） |
| GET, POST | `/categories` | カテゴリの一覧・作成 |
| GET, POST | `/expenses` | 支出の一覧・登録 |
| GET, PUT, DELETE | `/expenses/{id}` | 支出の取得・更新・削除 |
| GET | `/summary/monthly?year=&month=` | 月次集計 |
| POST | `/simulations/repayment` | 返済シミュレーション |

詳細（項目・データモデル）は [docs/design.md](docs/design.md) を参照。

## 進め方

1. README に「何を作るか・構成図・技術選定の理由」を先に書く
2. 作業は Issue に切り、機能ごとにブランチ→Pull Request→セルフレビュー→マージ
3. こまめにコミットする

詳細設計は `docs/` 配下の設計メモを参照。
