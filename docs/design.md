# 設計メモ

## 目的

ASP.NET Core の学習として、個人で開発しているお金の管理アプリ。支出の記録と、返済シミュレーションを扱う Web API。サンプルデータはすべて架空のものを使う。

## 機能範囲

- **認証**：ユーザー登録・ログイン（JWT、有効期限 2 時間）
- **カテゴリ**：ユーザーごとのカテゴリの一覧・作成（同一ユーザー内で名前は一意）
- **支出 CRUD**：日付／金額／カテゴリ／メモの登録・一覧・取得・更新・削除（自分のデータのみ操作可）
- **月次集計**：指定した年月の総支出とカテゴリ別合計
- **返済シミュレーション**：元金・年利・月返済額・開始年月から、完済月・総利息・総支払額・返済スケジュールを計算

## API 一覧

ベースパスは `/api/v1`。認証要のものは `Authorization: Bearer <JWT>` が必要。

| メソッド | パス | 認証 | 概要 |
|---|---|---|---|
| POST | `/auth/register` | 不要 | ユーザー登録（201、メール重複は 409） |
| POST | `/auth/login` | 不要 | ログインして JWT を取得（失敗は 401） |
| GET | `/categories` | 要 | 自分のカテゴリ一覧 |
| POST | `/categories` | 要 | カテゴリ作成（同名は 409） |
| GET | `/expenses` | 要 | 自分の支出一覧（日付の新しい順） |
| GET | `/expenses/{id}` | 要 | 支出を 1 件取得（なければ 404） |
| POST | `/expenses` | 要 | 支出を登録（自分のものでないカテゴリは 400） |
| PUT | `/expenses/{id}` | 要 | 支出を更新 |
| DELETE | `/expenses/{id}` | 要 | 支出を削除（204） |
| GET | `/summary/monthly?year=&month=` | 要 | 月次集計（総額とカテゴリ別合計） |
| POST | `/simulations/repayment` | 要 | 返済シミュレーション（完済できない条件は検証エラー） |

Development 環境では Swagger UI（`/swagger`）で確認できる。

### 主なリクエスト項目

- 登録・ログイン：`email`、`password`（登録時は 8〜100 文字）
- 支出：`categoryId`、`amount`（0.01 以上）、`spentOn`（日付）、`note`（任意、500 文字まで）
- 返済シミュレーション：`principal`、`annualRatePercent`（0〜100）、`monthlyPayment`、`startYear`、`startMonth`

## データモデル

### User

| 項目 | 型 | 備考 |
|---|---|---|
| Id | int | 主キー |
| Email | string(256) | 小文字化して保存、一意 |
| PasswordHash | string | ハッシュ化して保存（平文は持たない） |
| CreatedAt | datetime (UTC) | |

### Category

| 項目 | 型 | 備考 |
|---|---|---|
| Id | int | 主キー |
| UserId | int | User への外部キー（ユーザー削除時に連動削除） |
| Name | string(100) | (UserId, Name) で一意 |
| CreatedAt | datetime (UTC) | |

### Expense

| 項目 | 型 | 備考 |
|---|---|---|
| Id | int | 主キー |
| UserId | int | User への外部キー（ユーザー削除時に連動削除） |
| CategoryId | int | Category への外部キー（使用中のカテゴリは削除不可） |
| Amount | decimal(18,2) | 金額 |
| SpentOn | date | 支出日。(UserId, SpentOn) に索引 |
| Note | string(500)? | メモ（任意） |
| CreatedAt | datetime (UTC) | |

## 起動方法

前提：.NET SDK 8、PostgreSQL（または Docker）。

### 必要な環境変数

| 変数 | 内容 |
|---|---|
| `Jwt__Key` | JWT 署名鍵。32 文字以上。未設定・短すぎる場合は起動時にエラーになる |
| `ConnectionStrings__Default` | PostgreSQL の接続文字列 |

これらは `appsettings.json` には書かず、環境変数で渡す（コミットしない）。

### dotnet run

```bash
export Jwt__Key="<32文字以上のローカル用の値>"
export ConnectionStrings__Default="Host=localhost;Port=5432;Database=moneyapp;Username=moneyapp;Password=<パスワード>"
dotnet run --project src/MoneyApp.Api
```

### docker compose

```bash
cp .env.example .env   # 中の POSTGRES_PASSWORD を自分の値に書き換える（.env は Git 管理外）
docker compose up --build
```

API（http://localhost:8080）と PostgreSQL が起動する。`docker-compose.yml` にはローカル開発専用のダミーの `Jwt__Key` が入っている。DB のパスワードは `.env` の `POSTGRES_PASSWORD` で渡す（未設定だと compose がエラーで止まる）。本番相当の環境では、環境ごとに別の値を設定すること。

## 既知の未対応

- 現時点で特になし。
