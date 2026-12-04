export const WHATSAPP_NUMBER = '60179709386';

export function whatsappUrl(messageAr: string, messageEn: string, lang: 'ar' | 'en'): string {
  const text = lang === 'ar' ? messageAr : messageEn;
  return `https://wa.me/${WHATSAPP_NUMBER}?text=${encodeURIComponent(text)}`;
}
