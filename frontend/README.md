# Frontend

Bu proje [Angular CLI](https://github.com/angular/angular-cli) 21.0.1 ile oluşturuldu.

## Geliştirme sunucusu

Yerelde çalıştırmak için:

```bash
ng serve            # varsayılan 4200
# veya başka port:  ng serve --port 4201
```

Sunucu ayağa kalktığında tarayıcıda `http://localhost:4200/` (veya seçtiğiniz port) adresine gidin. Kaynak dosyalarda değişiklik yaptığınızda uygulama otomatik yeniden yüklenir.

## Kod şablonları (scaffolding)

Yeni bir bileşen üretmek için:

```bash
ng generate component component-name
```

Diğer şemaları (directive, pipe vb.) görmek için:

```bash
ng generate --help
```

## Derleme

Üretim derlemesi için:

```bash
ng build
```

Derleme çıktıları `dist/` klasörüne yazılır; varsayılan ayarlar üretim için optimize eder.

## Unit testleri çalıştırma

[Vitest](https://vitest.dev/) ile testleri çalıştırmak için:

```bash
ng test
```

## Uçtan uca testler

E2E testleri için (tercih ettiğiniz çerçeveyi ekleyerek):

```bash
ng e2e
```

## Ek kaynaklar

Angular CLI komutları ve ayrıntılı kullanım için: [Angular CLI Overview and Command Reference](https://angular.dev/tools/cli).
