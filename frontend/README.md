# EBT Frontend

React arayüzü; firma kaydı ve girişi, kullanıcı panosu ve yönetici ekranlarını içerir. API çağrıları `src/api.js` üzerinden yerel ASP.NET Core servisine gönderilir.

## Çalıştırma

```bash
npm install
npm start
```

Uygulama `http://localhost:3000` adresinde açılır. API varsayılan olarak `http://localhost:5287` adresinde çalışmalıdır.

Üretim derlemesi için `npm run build` komutunu kullanın. Derleme çıktısı `build/` Git'e eklenmez.
