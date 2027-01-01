using System.Globalization;

namespace NotsAndroid;

// Uygulamanın dilleri. Anahtar Türkçe yazının kendisidir.
public static class Dil
{
    public static readonly string[] Adlar =
        { "Türkçe", "English", "Español", "Deutsch", "Français", "Português", "Italiano",
          "Русский", "中文", "हिन्दी", "العربية", "日本語", "한국어", "Indonesia" };

    static readonly string[] Kodlar =
        { "tr-TR", "en-US", "es-ES", "de-DE", "fr-FR", "pt-BR", "it-IT",
          "ru-RU", "zh-CN", "hi-IN", "ar-EG", "ja-JP", "ko-KR", "id-ID" };

    public static int Secili
    {
        get => Preferences.Default.Get("Dil", TelefonDili());
        set => Preferences.Default.Set("Dil", value);
    }

    public static CultureInfo Kultur => new(Kodlar[Secili]);
    public static bool SagdanSola => Kodlar[Secili].StartsWith("ar");

    // İlk açılışta telefonun dili, listede yoksa İngilizce
    static int TelefonDili()
    {
        string dil = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
        int sira = Array.FindIndex(Kodlar, k => k.StartsWith(dil));
        return sira >= 0 ? sira : 1;
    }

    public static string T(string anahtar)
    {
        int dil = Secili;
        return dil > 0 && Ceviriler.TryGetValue(anahtar, out var c) ? c[dil - 1] : anahtar;
    }

    static readonly Dictionary<string, string[]> Ceviriler = new()
    {
        // ---- İki modlu editör (Canva metin + ibisPaint X stüdyo) ----
        { "İleri al", new[] { "Redo", "Rehacer", "Wiederherstellen", "Rétablir", "Refazer", "Ripristina", "Повторить", "重做", "पुनः करें", "إعادة", "やり直す", "다시 실행", "Ulangi" } },
        { "Kalınlık", new[] { "Thickness", "Grosor", "Stärke", "Épaisseur", "Espessura", "Spessore", "Толщина", "粗细", "मोटाई", "السماكة", "太さ", "두께", "Ketebalan" } },
        { "Opaklık", new[] { "Opacity", "Opacidad", "Deckkraft", "Opacité", "Opacidade", "Opacità", "Непрозрачность", "不透明度", "अपारदर्शिता", "التعتيم", "不透明度", "불투명도", "Opasitas" } },
        { "Fırça", new[] { "Brush", "Pincel", "Pinsel", "Pinceau", "Pincel", "Pennello", "Кисть", "画笔", "ब्रश", "فرشاة", "ブラシ", "브러시", "Kuas" } },
        { "Kağıt rengi", new[] { "Paper color", "Color de papel", "Papierfarbe", "Couleur du papier", "Cor do papel", "Colore carta", "Цвет бумаги", "纸张颜色", "कागज़ का रंग", "لون الورق", "用紙の色", "종이 색", "Warna kertas" } },
        { "Metin", new[] { "Text", "Texto", "Text", "Texte", "Texto", "Testo", "Текст", "文本", "टेक्स्ट", "نص", "テキスト", "텍스트", "Teks" } },
        { "Resim", new[] { "Image", "Imagen", "Bild", "Image", "Imagem", "Immagine", "Изображение", "图片", "छवि", "صورة", "画像", "이미지", "Gambar" } },
        { "Paneli gizle", new[] { "Hide panel", "Ocultar panel", "Panel ausblenden", "Masquer le panneau", "Ocultar painel", "Nascondi pannello", "Скрыть панель", "隐藏面板", "पैनल छिपाएँ", "إخفاء اللوحة", "パネルを隠す", "패널 숨기기", "Sembunyikan panel" } },
        { "Sayfa", new[] { "Page", "Página", "Seite", "Page", "Página", "Pagina", "Страница", "页面", "पृष्ठ", "صفحة", "ページ", "페이지", "Halaman" } },
        { "Kalem", new[] { "Pen", "Bolígrafo", "Stift", "Stylo", "Caneta", "Penna", "Ручка", "钢笔", "कलम", "قلم", "ペン", "만년필", "Pena" } },
        { "Marker", new[] { "Marker", "Marcador", "Marker", "Marqueur", "Marcador", "Pennarello", "Маркер", "马克笔", "मार्कर", "قلم تحديد", "マーカー", "마커", "Spidol" } },
        { "Paneli göster", new[] { "Show panel", "Mostrar panel", "Panel anzeigen", "Afficher le panneau", "Mostrar painel", "Mostra pannello", "Показать панель", "显示面板", "पैनल दिखाएँ", "إظهار اللوحة", "パネルを表示", "패널 표시", "Tampilkan panel" } },
        { "Klavye", new[] { "Keyboard", "Teclado", "Tastatur", "Clavier", "Teclado", "Tastiera", "Клавиатура", "键盘", "कीबोर्ड", "لوحة المفاتيح", "キーボード", "키보드", "Keyboard" } },
        { "Daireler", new[] { "Circles", "Círculos", "Kreise", "Cercles", "Círculos", "Cerchi", "Круги", "圆圈", "वृत्त", "دوائر", "円", "원형", "Lingkaran" } },
        { "Not stili", new[] { "Note style", "Estilo de nota", "Notizstil", "Style de note", "Estilo da nota", "Stile nota", "Стиль заметки", "笔记样式", "नोट शैली", "نمط الملاحظة", "ノートのスタイル", "노트 스타일", "Gaya catatan" } },
        { "Portre", new[] { "Portrait", "Vertical", "Hochformat", "Portrait", "Retrato", "Verticale", "Книжная", "纵向", "पोर्ट्रेट", "عمودي", "縦向き", "세로", "Potret" } },
        { "Yatay", new[] { "Landscape", "Horizontal", "Querformat", "Paysage", "Paisagem", "Orizzontale", "Альбомная", "横向", "लैंडस्केप", "أفقي", "横向き", "가로", "Lanskap" } },
        { "Uzun", new[] { "Long", "Largo", "Lang", "Long", "Longo", "Lungo", "Длинная", "长页", "लंबा", "طويل", "縦長", "긴 페이지", "Panjang" } },
        { "Temel", new[] { "Basic", "Básico", "Basis", "Essentiel", "Básico", "Base", "Основные", "基础", "बुनियादी", "أساسي", "基本", "기본형", "Dasar" } },
        { "Akademik", new[] { "Academic", "Académico", "Akademisch", "Études", "Acadêmico", "Studio", "Учебные", "学术", "शैक्षणिक", "أكاديمي", "学習", "학습", "Akademik" } },
        { "Planlayıcılar", new[] { "Planners", "Agendas", "Planer", "Agendas", "Planejadores", "Agende", "Планеры", "计划", "प्लानर", "المخططات", "プランナー", "플래너", "Perencana" } },
        { "Günlükler", new[] { "Journals", "Diarios", "Tagebücher", "Journaux", "Diários", "Diari", "Дневники", "日记", "डायरी", "اليوميات", "日記", "일기", "Jurnal" } },
        { "Boş sayfa", new[] { "Blank", "En blanco", "Leer", "Vierge", "Em branco", "Vuota", "Пустая", "空白", "खाली", "فارغة", "白紙", "빈 페이지", "Kosong" } },
        { "Çizgili", new[] { "Lined", "Rayada", "Liniert", "Lignée", "Pautada", "A righe", "В линейку", "横线", "रेखांकित", "مسطرة", "罫線", "줄 노트", "Bergaris" } },
        { "Çizgili (dar)", new[] { "Lined (narrow)", "Rayada (estrecha)", "Liniert (eng)", "Lignée (étroite)", "Pautada (estreita)", "Righe strette", "Узкая линейка", "窄横线", "संकरी रेखाएँ", "مسطرة ضيقة", "罫線（細）", "좁은 줄", "Garis rapat" } },
        { "Çizgili (geniş)", new[] { "Lined (wide)", "Rayada (ancha)", "Liniert (weit)", "Lignée (large)", "Pautada (larga)", "Righe larghe", "Широкая линейка", "宽横线", "चौड़ी रेखाएँ", "مسطرة واسعة", "罫線（太）", "넓은 줄", "Garis lebar" } },
        { "Kareli", new[] { "Grid", "Cuadrícula", "Kariert", "Quadrillée", "Quadriculada", "A quadretti", "В клетку", "方格", "ग्रिड", "مربعات", "方眼", "모눈", "Kotak" } },
        { "Kareli (küçük)", new[] { "Small grid", "Cuadrícula fina", "Kleinkariert", "Petits carreaux", "Quadriculado fino", "Quadretti piccoli", "Мелкая клетка", "小方格", "छोटा ग्रिड", "مربعات صغيرة", "方眼（小）", "작은 모눈", "Kotak kecil" } },
        { "Noktalı", new[] { "Dotted", "Punteada", "Gepunktet", "Pointillée", "Pontilhada", "Puntinata", "В точку", "点阵", "बिंदुदार", "منقطة", "ドット", "점 노트", "Titik" } },
        { "Cornell", new[] { "Cornell", "Cornell", "Cornell", "Cornell", "Cornell", "Cornell", "Корнелл", "康奈尔", "कॉर्नेल", "كورنيل", "コーネル", "코넬", "Cornell" } },
        { "Günlük plan", new[] { "Daily plan", "Plan diario", "Tagesplan", "Plan du jour", "Plano diário", "Piano giornaliero", "План дня", "日计划", "दैनिक योजना", "خطة يومية", "1日の予定", "일일 계획", "Rencana harian" } },
        { "Haftalık plan", new[] { "Weekly plan", "Plan semanal", "Wochenplan", "Plan hebdo", "Plano semanal", "Piano settimanale", "План недели", "周计划", "साप्ताहिक योजना", "خطة أسبوعية", "週間予定", "주간 계획", "Rencana mingguan" } },
        { "Yapılacaklar", new[] { "To-do", "Tareas", "Aufgaben", "À faire", "Tarefas", "Da fare", "Дела", "待办", "करने के काम", "المهام", "ToDo", "할 일", "Tugas" } },
        { "Günlük", new[] { "Journal", "Diario", "Tagebuch", "Journal", "Diário", "Diario", "Дневник", "日记", "डायरी", "يوميات", "日記", "일기", "Jurnal" } },
        { "Kapak ekle", new[] { "Add cover", "Añadir portada", "Cover hinzufügen", "Ajouter une couverture", "Adicionar capa", "Aggiungi copertina", "Добавить обложку", "添加封面", "कवर जोड़ें", "إضافة غلاف", "表紙を追加", "표지 추가", "Tambah sampul" } },
        { "PDF içe aktar", new[] { "Import PDF", "Importar PDF", "PDF importieren", "Importer un PDF", "Importar PDF", "Importa PDF", "Импорт PDF", "导入PDF", "PDF आयात करें", "استيراد PDF", "PDFを読み込む", "PDF 가져오기", "Impor PDF" } },
        { "Oluştur", new[] { "Create", "Crear", "Erstellen", "Créer", "Criar", "Crea", "Создать", "创建", "बनाएँ", "إنشاء", "作成", "만들기", "Buat" } },
        { "Dosya açılamadı.", new[] { "Could not open the file.", "No se pudo abrir el archivo.", "Datei konnte nicht geöffnet werden.", "Impossible d'ouvrir le fichier.", "Não foi possível abrir o arquivo.", "Impossibile aprire il file.", "Не удалось открыть файл.", "无法打开文件。", "फ़ाइल नहीं खुल सकी।", "تعذر فتح الملف.", "ファイルを開けませんでした。", "파일을 열 수 없습니다.", "Berkas tidak dapat dibuka." } },
        { "Yazı olarak", new[] { "As text", "Como texto", "Als Text", "En texte", "Como texto", "Come testo", "Текстом", "以文本", "टेक्स्ट के रूप में", "كنص", "テキストで", "텍스트로", "Sebagai teks" } },
        { "PDF olarak", new[] { "As PDF", "Como PDF", "Als PDF", "En PDF", "Como PDF", "Come PDF", "Как PDF", "以PDF", "PDF के रूप में", "كملف PDF", "PDFで", "PDF로", "Sebagai PDF" } },
        { "Ara...", new[] { "Search...", "Buscar...", "Suchen...", "Rechercher...", "Pesquisar...", "Cerca...", "Поиск...", "搜索...", "खोजें...", "بحث...", "検索...", "검색...", "Cari..." } },
        { "Tümü", new[] { "All", "Todas", "Alle", "Toutes", "Todas", "Tutte", "Все", "全部", "सभी", "الكل", "すべて", "전체", "Semua" } },
        { "Genel", new[] { "General", "General", "Allgemein", "Général", "Geral", "Generale", "Общее", "常规", "सामान्य", "عام", "一般", "일반", "Umum" } },
        { "İş", new[] { "Work", "Trabajo", "Arbeit", "Travail", "Trabalho", "Lavoro", "Работа", "工作", "काम", "العمل", "仕事", "업무", "Kerja" } },
        { "Okul", new[] { "School", "Escuela", "Schule", "École", "Escola", "Scuola", "Учёба", "学校", "स्कूल", "المدرسة", "学校", "학교", "Sekolah" } },
        { "Kişisel", new[] { "Personal", "Personal", "Privat", "Personnel", "Pessoal", "Personale", "Личное", "个人", "निजी", "شخصي", "プライベート", "개인", "Pribadi" } },
        { "Çöp kutusu", new[] { "Trash", "Papelera", "Papierkorb", "Corbeille", "Lixeira", "Cestino", "Корзина", "回收站", "ट्रैश", "المهملات", "ゴミ箱", "휴지통", "Sampah" } },
        { "Liste", new[] { "Checklist", "Lista", "Liste", "Liste", "Lista", "Elenco", "Список", "清单", "सूची", "قائمة", "リスト", "목록", "Daftar" } },
        { "Çizim", new[] { "Drawing", "Dibujo", "Zeichnung", "Dessin", "Desenho", "Disegno", "Рисунок", "绘图", "चित्र", "رسم", "手書き", "그리기", "Gambar" } },
        { "Sabitle", new[] { "Pin", "Fijar", "Anheften", "Épingler", "Fixar", "Fissa", "Закрепить", "置顶", "पिन करें", "تثبيت", "固定", "고정", "Sematkan" } },
        { "Renk", new[] { "Color", "Color", "Farbe", "Couleur", "Cor", "Colore", "Цвет", "颜色", "रंग", "اللون", "色", "색상", "Warna" } },
        { "Kilitle", new[] { "Lock", "Bloquear", "Sperren", "Verrouiller", "Bloquear", "Blocca", "Заблокировать", "锁定", "लॉक", "قفل", "ロック", "잠금", "Kunci" } },
        { "Paylaş", new[] { "Share", "Compartir", "Teilen", "Partager", "Compartilhar", "Condividi", "Поделиться", "分享", "साझा करें", "مشاركة", "共有", "공유", "Bagikan" } },
        { "Silgi", new[] { "Eraser", "Borrador", "Radierer", "Gomme", "Borracha", "Gomma", "Ластик", "橡皮擦", "रबर", "ممحاة", "消しゴム", "지우개", "Penghapus" } },
        { "Geri al", new[] { "Undo", "Deshacer", "Rückgängig", "Annuler", "Desfazer", "Annulla", "Отменить", "撤销", "पूर्ववत", "تراجع", "元に戻す", "실행 취소", "Urungkan" } },
        { "Madde ekle", new[] { "Add item", "Añadir elemento", "Eintrag hinzufügen", "Ajouter un élément", "Adicionar item", "Aggiungi voce", "Добавить пункт", "添加项目", "आइटम जोड़ें", "إضافة عنصر", "項目を追加", "항목 추가", "Tambah item" } },
        { "Fotoğraf kaldırılsın mı?", new[] { "Remove this photo?", "¿Quitar esta foto?", "Foto entfernen?", "Retirer cette photo ?", "Remover esta foto?", "Rimuovere la foto?", "Убрать фото?", "移除这张照片？", "फ़ोटो हटाएँ?", "إزالة هذه الصورة؟", "写真を削除しますか？", "사진을 제거할까요?", "Hapus foto ini?" } },
        { "kelime", new[] { "words", "palabras", "Wörter", "mots", "palavras", "parole", "слов", "词", "शब्द", "كلمة", "語", "단어", "kata" } },
        { "karakter", new[] { "characters", "caracteres", "Zeichen", "caractères", "caracteres", "caratteri", "знаков", "字符", "अक्षर", "حرف", "文字", "자", "karakter" } },
        { "Yeni PIN belirle (4 rakam)", new[] { "Set a new PIN (4 digits)", "Crea un PIN (4 dígitos)", "Neue PIN (4 Ziffern)", "Nouveau PIN (4 chiffres)", "Novo PIN (4 dígitos)", "Nuovo PIN (4 cifre)", "Новый PIN (4 цифры)", "设置新PIN（4位）", "नया PIN (4 अंक)", "رمز PIN جديد (4 أرقام)", "新しいPIN（4桁）", "새 PIN (4자리)", "PIN baru (4 angka)" } },
        { "PIN gir", new[] { "Enter PIN", "Introduce el PIN", "PIN eingeben", "Saisir le PIN", "Digite o PIN", "Inserisci PIN", "Введите PIN", "输入PIN", "PIN डालें", "أدخل رمز PIN", "PINを入力", "PIN 입력", "Masukkan PIN" } },
        { "Yanlış PIN", new[] { "Wrong PIN", "PIN incorrecto", "Falsche PIN", "PIN incorrect", "PIN incorreto", "PIN errato", "Неверный PIN", "PIN错误", "गलत PIN", "رمز PIN خاطئ", "PINが違います", "잘못된 PIN", "PIN salah" } },
        { "Geri yükle", new[] { "Restore", "Restaurar", "Wiederherstellen", "Restaurer", "Restaurar", "Ripristina", "Восстановить", "恢复", "वापस लाएँ", "استعادة", "復元", "복원", "Pulihkan" } },
        { "Kalıcı sil", new[] { "Delete forever", "Eliminar para siempre", "Endgültig löschen", "Supprimer définitivement", "Excluir de vez", "Elimina per sempre", "Удалить навсегда", "永久删除", "हमेशा के लिए हटाएँ", "حذف نهائي", "完全に削除", "영구 삭제", "Hapus permanen" } },
        { "Not çöp kutusuna taşınsın mı?", new[] { "Move note to trash?", "¿Mover a la papelera?", "In den Papierkorb?", "Mettre à la corbeille ?", "Mover para a lixeira?", "Spostare nel cestino?", "Переместить в корзину?", "移到回收站？", "ट्रैश में डालें?", "نقل إلى المهملات؟", "ゴミ箱に移動しますか？", "휴지통으로 옮길까요?", "Pindahkan ke sampah?" } },
        { "Notlar", new[] { "Notes", "Notas", "Notizen", "Notes", "Notas", "Note", "Заметки", "笔记", "नोट्स", "الملاحظات", "メモ", "메모", "Catatan" } },
        { "Yeni", new[] { "New", "Nuevo", "Neu", "Nouveau", "Novo", "Nuovo", "Новая", "新建", "नया", "جديد", "新規", "새 메모", "Baru" } },
        { "Favoriler", new[] { "Favorites", "Favoritos", "Favoriten", "Favoris", "Favoritos", "Preferiti", "Избранное", "收藏", "पसंदीदा", "المفضلة", "お気に入り", "즐겨찾기", "Favorit" } },
        { "Ayarlar", new[] { "Settings", "Ajustes", "Einstellungen", "Réglages", "Ajustes", "Impostazioni", "Настройки", "设置", "सेटिंग्स", "الإعدادات", "設定", "설정", "Setelan" } },
        { "Yeni Not", new[] { "New Note", "Nota nueva", "Neue Notiz", "Nouvelle note", "Nova nota", "Nuova nota", "Новая заметка", "新笔记", "नया नोट", "ملاحظة جديدة", "新しいメモ", "새 메모", "Catatan Baru" } },
        { "Düzenle", new[] { "Edit", "Editar", "Bearbeiten", "Modifier", "Editar", "Modifica", "Изменить", "编辑", "बदलें", "تعديل", "編集", "편집", "Edit" } },
        { "Henüz not yok", new[] { "No notes yet", "Aún no hay notas", "Noch keine Notizen", "Aucune note", "Ainda sem notas", "Ancora nessuna nota", "Пока нет заметок", "还没有笔记", "अभी कोई नोट नहीं", "لا توجد ملاحظات بعد", "メモはまだありません", "아직 메모가 없습니다", "Belum ada catatan" } },
        { "Not başlığı...", new[] { "Note title...", "Título...", "Titel...", "Titre...", "Título...", "Titolo...", "Заголовок...", "标题...", "शीर्षक...", "العنوان...", "タイトル...", "제목...", "Judul..." } },
        { "Buraya notunu yaz...", new[] { "Write your note here...", "Escribe tu nota...", "Schreibe deine Notiz...", "Écrivez votre note...", "Escreva sua nota...", "Scrivi la tua nota...", "Напишите заметку...", "在这里写笔记...", "यहाँ अपना नोट लिखें...", "اكتب ملاحظتك هنا...", "ここにメモを入力...", "여기에 메모를 입력하세요...", "Tulis catatanmu di sini..." } },
        { "Notu Kaydet", new[] { "Save Note", "Guardar nota", "Notiz speichern", "Enregistrer", "Salvar nota", "Salva nota", "Сохранить", "保存笔记", "नोट सहेजें", "حفظ الملاحظة", "保存", "메모 저장", "Simpan Catatan" } },
        { "Kaydet", new[] { "Save", "Guardar", "Speichern", "Enregistrer", "Salvar", "Salva", "Сохранить", "保存", "सहेजें", "حفظ", "保存", "저장", "Simpan" } },
        { "Favorilere ekle", new[] { "Add to favorites", "Añadir a favoritos", "Zu Favoriten", "Ajouter aux favoris", "Adicionar aos favoritos", "Aggiungi ai preferiti", "В избранное", "添加到收藏", "पसंदीदा में जोड़ें", "إضافة للمفضلة", "お気に入りに追加", "즐겨찾기 추가", "Tambah ke favorit" } },
        { "Favoriden çıkar", new[] { "Remove favorite", "Quitar de favoritos", "Aus Favoriten", "Retirer des favoris", "Remover dos favoritos", "Rimuovi dai preferiti", "Убрать из избранного", "取消收藏", "पसंदीदा से हटाएँ", "إزالة من المفضلة", "お気に入りから削除", "즐겨찾기 해제", "Hapus dari favorit" } },
        { "Kopyala", new[] { "Copy", "Copiar", "Kopieren", "Copier", "Copiar", "Copia", "Копировать", "复制", "कॉपी करें", "نسخ", "コピー", "복사", "Salin" } },
        { "Sil", new[] { "Delete", "Eliminar", "Löschen", "Supprimer", "Excluir", "Elimina", "Удалить", "删除", "हटाएँ", "حذف", "削除", "삭제", "Hapus" } },
        { "Bu not silinsin mi?", new[] { "Delete this note?", "¿Eliminar esta nota?", "Diese Notiz löschen?", "Supprimer cette note ?", "Excluir esta nota?", "Eliminare questa nota?", "Удалить эту заметку?", "删除这条笔记吗？", "यह नोट हटाएँ?", "هل تريد حذف هذه الملاحظة؟", "このメモを削除しますか？", "이 메모를 삭제할까요?", "Hapus catatan ini?" } },
        { "Evet", new[] { "Yes", "Sí", "Ja", "Oui", "Sim", "Sì", "Да", "是", "हाँ", "نعم", "はい", "예", "Ya" } },
        { "İptal", new[] { "Cancel", "Cancelar", "Abbrechen", "Annuler", "Cancelar", "Annulla", "Отмена", "取消", "रद्द करें", "إلغاء", "キャンセル", "취소", "Batal" } },
        { "Tamam", new[] { "OK", "Aceptar", "OK", "OK", "OK", "OK", "ОК", "好", "ठीक", "حسنًا", "OK", "확인", "OK" } },
        { "Başlıksız Not", new[] { "Untitled Note", "Nota sin título", "Ohne Titel", "Sans titre", "Sem título", "Senza titolo", "Без названия", "无标题笔记", "बिना शीर्षक", "بدون عنوان", "無題のメモ", "제목 없음", "Tanpa Judul" } },
        { "Olmadı", new[] { "Error", "Error", "Fehler", "Erreur", "Erro", "Errore", "Ошибка", "出错了", "त्रुटि", "خطأ", "エラー", "오류", "Gagal" } },
        { "Fotoğraf açılamadı.", new[] { "Could not open the photo.", "No se pudo abrir la foto.", "Foto konnte nicht geöffnet werden.", "Impossible d'ouvrir la photo.", "Não foi possível abrir a foto.", "Impossibile aprire la foto.", "Не удалось открыть фото.", "无法打开照片。", "फ़ोटो नहीं खुल सकी।", "تعذر فتح الصورة.", "写真を開けませんでした。", "사진을 열 수 없습니다.", "Foto tidak dapat dibuka." } },
        { "Dil", new[] { "Language", "Idioma", "Sprache", "Langue", "Idioma", "Lingua", "Язык", "语言", "भाषा", "اللغة", "言語", "언어", "Bahasa" } },
        { "Temalar", new[] { "Themes", "Temas", "Designs", "Thèmes", "Temas", "Temi", "Темы", "主题", "थीम", "السمات", "テーマ", "테마", "Tema" } },
        { "Düz renk", new[] { "Solid color", "Color liso", "Einfarbig", "Couleur unie", "Cor sólida", "Tinta unita", "Сплошной цвет", "纯色", "सादा रंग", "لون موحد", "単色", "단색", "Warna polos" } },
        { "Fotoğraf", new[] { "Photo", "Foto", "Foto", "Photo", "Foto", "Foto", "Фото", "照片", "फ़ोटो", "صورة", "写真", "사진", "Foto" } },
        { "Galeriden fotoğraf seç", new[] { "Choose from gallery", "Elegir de la galería", "Aus Galerie wählen", "Choisir dans la galerie", "Escolher da galeria", "Scegli dalla galleria", "Выбрать из галереи", "从相册选择", "गैलरी से चुनें", "اختر من المعرض", "ギャラリーから選ぶ", "갤러리에서 선택", "Pilih dari galeri" } },
        { "Fotoğraf karartma", new[] { "Photo dimming", "Oscurecer foto", "Foto abdunkeln", "Assombrir la photo", "Escurecer foto", "Scurisci foto", "Затемнение фото", "照片变暗", "फ़ोटो धुंधलापन", "تعتيم الصورة", "写真の暗さ", "사진 어둡게", "Gelapkan foto" } },
        { "Arka plan görseli seç", new[] { "Choose background image", "Elegir imagen de fondo", "Hintergrundbild auswählen", "Choisir une image d'arrière-plan", "Escolher imagem de fundo", "Scegli immagine di sfondo", "Выбрать фон", "选择背景图片", "बैकग्राउंड छवि चुनें", "اختيار صورة الخلفية", "背景画像を選択", "배경 이미지 선택", "Pilih gambar latar belakang" } },
        { "Varsayılana sıfırla", new[] { "Reset to default", "Restablecer valores", "Auf Standard zurücksetzen", "Réinitialiser", "Redefinir", "Ripristina", "Сбросить", "恢复默认", "डिफ़ॉल्ट पर रीसेट करें", "إعادة الافتراضي", "初期に戻す", "기본값으로 재설정", "Atur ulang ke default" } },
        { "Galeriden görsel seç", new[] { "Choose image from gallery", "Elegir imagen de la galería", "Bild aus Galerie wählen", "Choisir une image dans la galerie", "Escolher imagem da galeria", "Scegli immagine dalla galleria", "Выбрать из галереи", "从相册选择图片", "गैलरी से छवि चुनें", "اختيار صورة من المعرض", "ギャラリーから画像を選択", "갤러리에서 이미지 선택", "Pilih gambar dari galeri" } },
        { "Kendi rengin: ton", new[] { "Your color: hue", "Tu color: tono", "Eigene Farbe: Ton", "Votre couleur : teinte", "Sua cor: tom", "Il tuo colore: tinta", "Свой цвет: тон", "自定义颜色：色相", "अपना रंग: ह्यू", "لونك: درجة اللون", "カスタム色：色相", "내 색상: 색조", "Warnamu: rona" } },
        { "Canlılık", new[] { "Saturation", "Saturación", "Sättigung", "Saturation", "Saturação", "Saturazione", "Насыщенность", "饱和度", "संतृप्ति", "التشبع", "彩度", "채도", "Saturasi" } },
        { "Parlaklık", new[] { "Brightness", "Brillo", "Helligkeit", "Luminosité", "Brilho", "Luminosità", "Яркость", "亮度", "चमक", "السطوع", "明るさ", "밝기", "Kecerahan" } },
        { "Yazı tipi", new[] { "Font", "Fuente", "Schriftart", "Police", "Fonte", "Carattere", "Шрифт", "字体", "फ़ॉन्ट", "الخط", "フォント", "글꼴", "Font" } },
        { "Yazı boyutu", new[] { "Text size", "Tamaño de letra", "Schriftgröße", "Taille du texte", "Tamanho do texto", "Dimensione testo", "Размер текста", "字体大小", "अक्षर आकार", "حجم الخط", "文字サイズ", "글자 크기", "Ukuran teks" } },
        { "Yazı rengi", new[] { "Text color", "Color de letra", "Schriftfarbe", "Couleur du texte", "Cor do texto", "Colore testo", "Цвет текста", "文字颜色", "अक्षर रंग", "لون الخط", "文字の色", "글자 색", "Warna teks" } },
        { "Cam", new[] { "Glass", "Cristal", "Glas", "Verre", "Vidro", "Vetro", "Стекло", "玻璃", "काँच", "الزجاج", "ガラス", "유리", "Kaca" } },
        { "Cam yoğunluğu", new[] { "Glass density", "Densidad del cristal", "Glasdichte", "Densité du verre", "Densidade do vidro", "Densità del vetro", "Плотность стекла", "玻璃浓度", "काँच का घनत्व", "كثافة الزجاج", "ガラスの濃さ", "유리 농도", "Kepekatan kaca" } },
        { "Köşe yuvarlaklığı", new[] { "Corner roundness", "Redondez de esquinas", "Eckenrundung", "Arrondi des coins", "Arredondamento", "Arrotondamento", "Скругление углов", "圆角", "कोनों की गोलाई", "استدارة الزوايا", "角の丸み", "모서리 둥글기", "Lengkung sudut" } },
        { "Mercek gücü", new[] { "Lens strength", "Fuerza de la lente", "Linsenstärke", "Force de la loupe", "Força da lente", "Forza della lente", "Сила линзы", "透镜强度", "लेंस की ताकत", "قوة العدسة", "レンズの強さ", "렌즈 강도", "Kekuatan lensa" } },
        { "Alt çubuk koyuluğu", new[] { "Bar darkness", "Oscuridad de la barra", "Leistendunkelheit", "Opacité de la barre", "Escuridão da barra", "Scurezza della barra", "Темнота панели", "底栏深度", "बार का गहरापन", "قتامة الشريط", "バーの濃さ", "하단 바 어둡기", "Kegelapan bilah" } },
        { "Tarihi göster", new[] { "Show date", "Mostrar fecha", "Datum anzeigen", "Afficher la date", "Mostrar data", "Mostra data", "Показывать дату", "显示日期", "तारीख दिखाएँ", "إظهار التاريخ", "日付を表示", "날짜 표시", "Tampilkan tanggal" } },
        { "Titreşim", new[] { "Vibration", "Vibración", "Vibration", "Vibration", "Vibração", "Vibrazione", "Вибрация", "振动", "कंपन", "الاهتزاز", "バイブ", "진동", "Getaran" } },
        { "Varsayılana dön", new[] { "Reset to default", "Restablecer", "Zurücksetzen", "Réinitialiser", "Restaurar padrão", "Ripristina", "Сбросить", "恢复默认", "डिफ़ॉल्ट पर लौटें", "استعادة الافتراضي", "初期設定に戻す", "기본값 복원", "Kembalikan default" } },
        { "Okyanus", new[] { "Ocean", "Océano", "Ozean", "Océan", "Oceano", "Oceano", "Океан", "海洋", "महासागर", "المحيط", "海", "바다", "Samudra" } },
        { "Gece", new[] { "Night", "Noche", "Nacht", "Nuit", "Noite", "Notte", "Ночь", "夜晚", "रात", "الليل", "夜", "밤", "Malam" } },
        { "Gün batımı", new[] { "Sunset", "Atardecer", "Sonnenuntergang", "Coucher de soleil", "Pôr do sol", "Tramonto", "Закат", "日落", "सूर्यास्त", "الغروب", "夕焼け", "노을", "Senja" } },
        { "Orman", new[] { "Forest", "Bosque", "Wald", "Forêt", "Floresta", "Foresta", "Лес", "森林", "जंगल", "الغابة", "森", "숲", "Hutan" } },
        { "Mor", new[] { "Purple", "Morado", "Lila", "Violet", "Roxo", "Viola", "Фиолетовый", "紫色", "बैंगनी", "بنفسجي", "紫", "보라", "Ungu" } },
        { "Gül", new[] { "Rose", "Rosa", "Rose", "Rose", "Rosa", "Rosa", "Роза", "玫瑰", "गुलाब", "وردي", "ローズ", "장미", "Mawar" } },
        { "Gri", new[] { "Gray", "Gris", "Grau", "Gris", "Cinza", "Grigio", "Серый", "灰色", "धूसर", "رمادي", "グレー", "회색", "Abu-abu" } },
        { "Normal", new[] { "Normal", "Normal", "Normal", "Normal", "Normal", "Normale", "Обычный", "常规", "सामान्य", "عادي", "標準", "기본", "Normal" } },
        { "Klasik", new[] { "Classic", "Clásica", "Klassisch", "Classique", "Clássica", "Classico", "Классика", "经典", "क्लासिक", "كلاسيكي", "クラシック", "클래식", "Klasik" } },
        { "Daktilo", new[] { "Typewriter", "Máquina", "Schreibmaschine", "Machine à écrire", "Máquina", "Macchina", "Машинка", "打字机", "टाइपराइटर", "آلة كاتبة", "タイプ", "타자기", "Mesin tik" } },
        { "El yazısı", new[] { "Handwriting", "Manuscrita", "Handschrift", "Manuscrite", "Manuscrita", "Corsivo", "Рукописный", "手写", "हस्तलेख", "خط يد", "手書き", "손글씨", "Tulisan tangan" } },
        { "Rahat", new[] { "Casual", "Informal", "Locker", "Décontractée", "Casual", "Informale", "Свободный", "休闲", "कैज़ुअल", "مريح", "カジュアル", "캐주얼", "Santai" } },
        { "Dar", new[] { "Narrow", "Estrecha", "Schmal", "Étroite", "Estreita", "Stretto", "Узкий", "窄体", "संकरा", "ضيق", "細長", "좁게", "Sempit" } },
        { "İnce", new[] { "Light", "Fina", "Dünn", "Fine", "Fina", "Sottile", "Тонкий", "细体", "पतला", "رفيع", "細字", "얇게", "Tipis" } },
        { "Beyaz", new[] { "White", "Blanco", "Weiß", "Blanc", "Branco", "Bianco", "Белый", "白色", "सफ़ेद", "أبيض", "白", "흰색", "Putih" } },
        { "Krem", new[] { "Cream", "Crema", "Creme", "Crème", "Creme", "Crema", "Кремовый", "米色", "क्रीम", "كريمي", "クリーム", "크림", "Krem" } },
        { "Buz", new[] { "Ice", "Hielo", "Eis", "Glace", "Gelo", "Ghiaccio", "Лёд", "冰蓝", "बर्फ़", "ثلجي", "アイス", "얼음", "Es" } },
        { "Pembe", new[] { "Pink", "Rosado", "Pink", "Rose vif", "Rosa-claro", "Rosa chiaro", "Розовый", "粉色", "गुलाबी", "زهري", "ピンク", "분홍", "Merah muda" } },
        { "Nane", new[] { "Mint", "Menta", "Minze", "Menthe", "Menta", "Menta", "Мятный", "薄荷", "पुदीना", "نعناعي", "ミント", "민트", "Mint" } },
        { "Saydam", new[] { "Clear", "Transparente", "Klar", "Transparent", "Transparente", "Trasparente", "Прозрачный", "透明", "पारदर्शी", "شفاف", "透明", "투명", "Bening" } },
        { "Mavi", new[] { "Blue", "Azul", "Blau", "Bleu", "Azul", "Blu", "Синий", "蓝色", "नीला", "أزرق", "青", "파랑", "Biru" } },
        { "Yeşil", new[] { "Green", "Verde", "Grün", "Vert", "Verde", "Verde", "Зелёный", "绿色", "हरा", "أخضر", "緑", "초록", "Hijau" } },
        { "Altın", new[] { "Gold", "Oro", "Gold", "Or", "Dourado", "Oro", "Золото", "金色", "सुनहरा", "ذهبي", "ゴールド", "금색", "Emas" } },
        { "Siyah", new[] { "Black", "Negro", "Schwarz", "Noir", "Preto", "Nero", "Чёрный", "黑色", "काला", "أسود", "黒", "검정", "Hitam" } },
        { "En yeni", new[] { "Newest", "Más nuevas", "Neueste", "Plus récentes", "Mais novas", "Più recenti", "Новые", "最新", "नवीनतम", "الأحدث", "新しい順", "최신순", "Terbaru" } },
        { "En eski", new[] { "Oldest", "Más antiguas", "Älteste", "Plus anciennes", "Mais antigas", "Più vecchie", "Старые", "最早", "सबसे पुराने", "الأقدم", "古い順", "오래된순", "Terlama" } },
        { "Sabiti kaldır", new[] { "Unpin", "Desfijar", "Losheften", "Détacher", "Desafixar", "Rilascia", "Открепить", "取消置顶", "पिन हटाएँ", "إلغاء التثبيت", "固定を解除", "고정 해제", "Lepas sematkan" } },
        { "Klasöre taşı", new[] { "Move to folder", "Mover a carpeta", "In Ordner verschieben", "Déplacer dans un dossier", "Mover para a pasta", "Sposta in cartella", "Переместить в папку", "移动到文件夹", "फ़ोल्डर में ले जाएँ", "نقل إلى مجلد", "フォルダに移動", "폴더로 이동", "Pindahkan ke folder" } },
        { "Etiketler", new[] { "Tags", "Etiquetas", "Tags", "Étiquettes", "Etiquetas", "Etichette", "Теги", "标签", "टैग", "علامات", "タグ", "태그", "Tag" } },
        { "Etiketleri virgülle ayır", new[] { "Separate tags with commas", "Separa las etiquetas con comas", "Tags mit Kommas trennen", "Séparez les étiquettes par des virgules", "Separe as etiquetas por vírgulas", "Separa le etichette con virgole", "Разделяйте теги запятыми", "用逗号分隔标签", "टैग को अल्पविराम से अलग करें", "افصل العلامات بفواصل", "タグはカンマで区切る", "쉼표로 태그 구분", "Pisahkan tag dengan koma" } },
        { "Klasör", new[] { "Folder", "Carpeta", "Ordner", "Dossier", "Pasta", "Cartella", "Папка", "文件夹", "फ़ोल्डर", "مجلد", "フォルダ", "폴더", "Folder" } },
        { "Klasörler", new[] { "Folders", "Carpetas", "Ordner", "Dossiers", "Pastas", "Cartelle", "Папки", "文件夹", "फ़ोल्डर", "المجلدات", "フォルダ", "폴더", "Folder" } },
        { "Yeni klasör", new[] { "New folder", "Nueva carpeta", "Neuer Ordner", "Nouveau dossier", "Nova pasta", "Nuova cartella", "Новая папка", "新建文件夹", "नया फ़ोल्डर", "مجلد جديد", "新しいフォルダ", "새 폴더", "Folder baru" } },
        { "Klasör adı", new[] { "Folder name", "Nombre de carpeta", "Ordnername", "Nom du dossier", "Nome da pasta", "Nome cartella", "Название папки", "文件夹名称", "फ़ोल्डर का नाम", "اسم المجلد", "フォルダ名", "폴더 이름", "Nama folder" } },
        { "Yeniden adlandır", new[] { "Rename", "Renombrar", "Umbenennen", "Renommer", "Renomear", "Rinomina", "Переименовать", "重命名", "नाम बदलें", "إعادة تسمية", "名前を変更", "이름 변경", "Ubah nama" } },
        { "Emoji değiştir", new[] { "Change emoji", "Cambiar emoji", "Emoji ändern", "Changer d'émoji", "Alterar emoji", "Cambia emoji", "Сменить эмодзи", "更改表情", "इमोजी बदलें", "تغيير الإيموجي", "絵文字を変更", "이모지 변경", "Ganti emoji" } },
        { "Klasör silinsin mi?", new[] { "Delete folder?", "¿Eliminar la carpeta?", "Ordner löschen?", "Supprimer le dossier ?", "Excluir a pasta?", "Eliminare la cartella?", "Удалить папку?", "删除文件夹？", "फ़ोल्डर हटाएँ?", "حذف المجلد؟", "フォルダを削除しますか？", "폴더를 삭제할까요?", "Hapus folder?" } },
        { "Notlar \"Genel\" klasörüne taşınacak.", new[] { "Notes will be moved to \"General\".", "Las notas se moverán a \"General\".", "Notizen werden nach \"Allgemein\" verschoben.", "Les notes seront déplacées dans « Général ».", "As notas serão movidas para \"Geral\".", "Le note verranno spostate in « Generale ».", "Заметки будут перемещены в «Общее».", "笔记将移动到“常规”。", "नोट्स को \"सामान्य\" में ले जाएँ।", "ستُنقل الملاحظات إلى \"عام\"。", "メモは「一般」に移動されます。", "메모가 \"일반\" 폴더로 이동합니다.", "Catatan akan dipindahkan ke \"Umum\"." } },
        { "Bu klasör zaten var.", new[] { "This folder already exists.", "Esta carpeta ya existe.", "Dieser Ordner existiert bereits.", "Ce dossier existe déjà.", "Esta pasta já existe.", "Questa cartella esiste già.", "Эта папка уже существует.", "该文件夹已存在。", "यह फ़ोल्डर पहले से मौजूद है。", "هذا المجلد موجود بالفعل.", "このフォルダは既に存在します。", "이 폴더는 이미 있습니다.", "Folder ini sudah ada." } },
    };
}
