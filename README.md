# StampPodpisPDF — Расширение для Pilot-ICE Enterprise

**StampPodpisPDF** — это пользовательское расширение (плагин) для системы **Pilot-ICE Enterprise**, разработанное на основе примера `Ascon.SDK.GraphicSample`. Оно позволяет сотрудникам вставлять графический штамп (факсимиле) своей подписи в документы формата **PDF**.

## Основная информация
* **Название:** StampPodpisPDF
* **Основа:** `Ascon.SDK.GraphicSample`
* **Версия:** 2.0.0.0
* **Размер:** 2,4 МБ
* **Тип:** Extension (`Ascon.Pilot.SDK`)

## Логика работы
1. **Запуск из просмотрщика:**  
   Плагин добавляет кнопку вставки штампа на панель инструментов обозревателя документов.
2. **Проверка прав (наличие запроса на подпись):**  
   Штамп можно вставить **только при наличии запроса на подпись** к текущему документу. Если идентификатор пользователя не найден среди подписантов, выводится сообщение: *«Доступ запрещен. У вас нет прав на вставку штампа. Ваш идентификатор не найден среди подписантов этого документа.»*
3. **Проверка файла штампа:**  
   Если путь к изображению в настройках не задан или файл отсутствует по указанному пути, появляется предупреждение: *«Ошибка. Файл штампа не найден. Проверьте настройки.»*
4. **Работа со штампом на документе:**  
   Выбранный штамп можно вставлять **многократно на разных страницах**, свободно **перетаскивать** и **удалять**.

## Настройка графического слоя
В окне настроек плагина оставлены только три параметра:
* **Файл сканированной подписи** — путь к изображению (поддерживаются форматы `*.jpg`, `*.jpeg`, `*.png`).
* **Масштаб** — коэффициент масштабирования изображения (например, `0,1`).
* **Угол поворота** — угол поворота штампа в градусах (например, `0`).

---

# StampPodpisPDF — Pilot-ICE Enterprise Extension

**StampPodpisPDF** is a custom extension (plugin) for **Pilot-ICE Enterprise** built on top of `Ascon.SDK.GraphicSample`. It enables employees to place a graphic signature stamp (facsimile) onto **PDF** documents.

## Overview
* **Name:** StampPodpisPDF
* **Base:** `Ascon.SDK.GraphicSample`
* **Version:** 2.0.0.0
* **Size:** 2.4 MB
* **Type:** Extension (`Ascon.Pilot.SDK`)

## How It Works
1. **Viewer Toolbar Button:**  
   Adds a stamp insertion button directly to the document viewer toolbar.
2. **Permission Check (Signature Request):**  
   Placing a stamp is allowed **only if there is an active signature request** for the document. If the user's ID is not listed among the document's signers, an error dialog is displayed: *"Доступ запрещен. У вас нет прав на вставку штампа. Ваш идентификатор не найден среди подписантов этого документа."*
3. **Stamp File Validation:**  
   If the image file is missing or cannot be found at the configured path, the plugin shows a warning: *"Ошибка. Файл штампа не найден. Проверьте настройки."*
4. **Stamp Placement:**  
   The stamp can be placed **multiple times across different pages**, freely **dragged**, and **deleted**.

## Graphic Layer Settings
The settings dialog is simplified to three parameters:
* **Файл сканированной подписи** (Scanned signature file) — path to the image (`*.jpg`, `*.jpeg`, `*.png` supported).
* **Масштаб** (Scale) — scaling factor (e.g., `0.1`).
* **Угол поворота** (Rotation angle) — rotation in degrees (e.g., `0`).
