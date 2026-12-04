# Parbad with Angular, React and Vue

One ASP.NET Core backend and three client apps that use it: Angular, React and Vue.

| App | Folder | Address |
|---|---|---|
| Backend | this folder | http://localhost:5000 |
| Angular | [ClientApps/Angular](ClientApps/Angular) | http://localhost:4200 |
| React (Vite) | [ClientApps/React](ClientApps/React) | http://localhost:5173 |
| Vue (Vite) | [ClientApps/Vue](ClientApps/Vue) | http://localhost:5174 |

## How it works

1. The client app sends the payment to `POST /payment/pay`.
2. The backend requests the payment with Parbad. Instead of taking the customer to the gateway itself, it returns the
   transporter's descriptor: the `type` (`Redirect` or `Post`), the `url` of the gateway, and the `form` fields to post.
3. The client app takes the customer to the gateway (`transport.ts` in each app).
4. The gateway sends the customer back to the backend (`/payment/verify`), which verifies the payment and sends the
   customer to `/payment-result/{orderId}` of the client app that started the payment.
5. The client app shows the order (`GET /order/{id}`).

The backend only accepts the client apps listed in `ClientApps` in [appsettings.json](appsettings.json).

The sample uses the Parbad Virtual Gateway, so no bank account is needed. Mellat is configured with fake credentials
to show a failed request.

## Run everything with Docker

```shell
docker compose up --build
```

## Run without Docker

You need the .NET 10 SDK and Node.js 24.

```shell
dotnet run
```

Then, in another terminal per app:

```shell
cd ClientApps/Angular
npm install
npm start
```

```shell
cd ClientApps/React    # or ClientApps/Vue
npm install
npm run dev
```
