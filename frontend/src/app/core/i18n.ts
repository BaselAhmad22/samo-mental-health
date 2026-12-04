export type Lang = 'ar' | 'en';

export const DICT = {
  brand: { ar: 'سمو', en: 'Samo' },
  brandFull: {
    ar: 'منصة سمو للصحة النفسية والدعم النفسي',
    en: 'Samo Platform for Mental Health & Support'
  },
  navHome: { ar: 'الرئيسية', en: 'Home' },
  navServices: { ar: 'الخدمات', en: 'Services' },
  navTeam: { ar: 'الفريق', en: 'Team' },
  navBook: { ar: 'حجز موعد', en: 'Book' },
  heroEyebrow: { ar: 'مساحة آمنة · دعم لطيف', en: 'A safe space · Gentle support' },
  heroTitle: {
    ar: 'خذ نفساً. نحن هنا لنرافقك بخطوات هادئة.',
    en: 'Take a breath. We walk with you, gently.'
  },
  heroLead: {
    ar: 'منصة سمو تقدّم دعماً نفسياً مهنياً بلغة بسيطة، وجلسات مرنة، وفريق يضع راحتك أولاً.',
    en: 'Samo offers professional mental health support in plain language, flexible sessions, and a team that puts your comfort first.'
  },
  ctaBook: { ar: 'احجز جلستك', en: 'Book a session' },
  ctaServices: { ar: 'تعرّف على خدماتنا', en: 'Explore services' },
  trust1: { ar: 'خصوصية كاملة', en: 'Full privacy' },
  trust2: { ar: 'أخصائيون مرخّصون', en: 'Licensed specialists' },
  trust3: { ar: 'عربي وإنجليزي', en: 'Arabic & English' },
  servicesTitle: { ar: 'خدمات مصمّمة لراحتك', en: 'Services designed for ease' },
  servicesLead: {
    ar: 'اختر ما يناسبك اليوم. لا ضغط، ولا أحكام — فقط مساحة واضحة للبدء.',
    en: 'Choose what fits today. No pressure, no judgment — just a clear place to begin.'
  },
  minutes: { ar: 'دقيقة', en: 'min' },
  fromPrice: { ar: 'ابتداءً من', en: 'From' },
  teamTitle: { ar: 'فريق يرافقك بهدوء', en: 'A team that walks gently with you' },
  teamLead: {
    ar: 'وجوه حقيقية، خبرة مهنية، ونهج إنساني يضعك في المركز.',
    en: 'Real people, professional care, and a human approach centered on you.'
  },
  years: { ar: 'سنوات خبرة', en: 'years experience' },
  bookTitle: { ar: 'احجز موعدك بخطوات بسيطة', en: 'Book in a few calm steps' },
  bookLead: {
    ar: 'املأ التفاصيل وسنعود إليك لتأكيد الموعد في أقرب وقت.',
    en: 'Share a few details and we will confirm your appointment soon.'
  },
  labelName: { ar: 'الاسم الكامل', en: 'Full name' },
  labelPhone: { ar: 'رقم الهاتف', en: 'Phone number' },
  labelEmail: { ar: 'البريد (اختياري)', en: 'Email (optional)' },
  labelService: { ar: 'الخدمة', en: 'Service' },
  labelTherapist: { ar: 'الأخصائي (اختياري)', en: 'Therapist (optional)' },
  labelDate: { ar: 'التاريخ', en: 'Date' },
  labelTime: { ar: 'الوقت', en: 'Time' },
  labelNotes: { ar: 'ملاحظات (اختياري)', en: 'Notes (optional)' },
  anyTherapist: { ar: 'أي أخصائي متاح', en: 'Any available therapist' },
  submit: { ar: 'إرسال طلب الحجز', en: 'Submit booking' },
  submitting: { ar: 'جارٍ الإرسال...', en: 'Sending...' },
  successTitle: { ar: 'وصلنا طلبك', en: 'We received your request' },
  reference: { ar: 'رقم الحجز', en: 'Booking reference' },
  loading: { ar: 'جارٍ التحميل...', en: 'Loading...' },
  footerNote: {
    ar: 'سمو · مساحة هادئة للصحة النفسية',
    en: 'Samo · A calm space for mental health'
  },
  selectService: { ar: 'اختر خدمة', en: 'Select a service' },
  selectTime: { ar: 'اختر وقتاً', en: 'Select a time' },
  noSlots: { ar: 'لا توجد أوقات متاحة لهذا اليوم', en: 'No slots available for this day' },
  errorGeneric: { ar: 'تعذّر إرسال الطلب. حاول مرة أخرى.', en: 'Could not submit. Please try again.' }
} as const;

export type DictKey = keyof typeof DICT;
