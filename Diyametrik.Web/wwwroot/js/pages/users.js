import { createTable } from '../data-table.js';
import { badge, iconButton } from '../elements.js';
import { bindModalForm, runAction } from '../management.js';

const ADDRESS = '/yonetim/yoneticiler';
const time = new Intl.DateTimeFormat('tr-TR', { day: 'numeric', month: 'long', year: 'numeric', hour: '2-digit', minute: '2-digit' });

const isSuperAdmin = row => row.role === 'SuperAdmin';


export async function open(view, signal) {
    const table = createTable(view, signal, {
        url: `${ADDRESS}/liste`,
        unit: 'yönetici',
        columns: [
            { title: 'Ad Soyad', sort: 'name', render: row => `${row.firstName} ${row.lastName}` },
            { title: 'E-posta', sort: 'email', isWide: true, render: row => row.email },
            { title: 'Yetki', render: row => isSuperAdmin(row) ? badge('Süper Yönetici', 'primary') : badge('Yönetici') },
            { title: 'Son Giriş', sort: 'lastLoginAt', isWide: true, render: row => row.lastLoginAt ? time.format(new Date(row.lastLoginAt)) : 'Henüz girmedi' }
        ],
        getActions: row => [
            iconButton('key', 'Şifresini Yenile', () => openPassword(`${ADDRESS}/${row.id}/sifre`)),
            isSuperAdmin(row) ? null : iconButton('trash', 'Yöneticiyi Sil', () => runAction(table, 'delete', `${ADDRESS}/${row.id}`, {
                title: 'Yönetici Silinsin mi?',
                text: `${row.firstName} ${row.lastName} artık giriş yapamaz, açık oturumu da kapanır.`,
                action: 'Sil'
            }))
        ]
    });

    const openCreate = bindModalForm('user-create', { table });
    const openPassword = bindModalForm('user-password', { method: 'PUT', table });
    view.querySelector('[data-create]').addEventListener('click', () => openCreate(ADDRESS));
    await table.ready;
}
