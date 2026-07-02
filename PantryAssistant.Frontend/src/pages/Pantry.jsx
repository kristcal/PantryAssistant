import { useState, useEffect, useCallback } from 'react';
import Layout from '../components/Layout';
import api from '../api/axios';
import { Plus, Trash2, X, AlertCircle, Package, Search } from 'lucide-react';

function getItemExpiryDate(item) {
  const raw = item.expirationDate ?? item.expiryDate ?? item.expireDate ?? item.expiry ?? null;
  // Ignore C# DateTime.MinValue (0001-01-01) which means "not set"
  if (!raw || raw.startsWith('0001')) return null;
  return raw;
}

function getDaysUntilExpiry(dateString) {
  if (!dateString) return null;
  const [y, m, d] = dateString.substring(0, 10).split('-').map(Number);
  const expiry = new Date(y, m - 1, d);
  const today = new Date();
  today.setHours(0, 0, 0, 0);
  return Math.ceil((expiry - today) / 86400000);
}

function ExpiryInfo({ expiryDate }) {
  const days = getDaysUntilExpiry(expiryDate);
  if (days === null) return <span className="text-gray-300 text-sm">–</span>;
  if (days <= 0)
    return <span className="text-red-600 text-sm font-semibold">Isteklo</span>;
  if (days === 1)
    return <span className="text-red-600 text-sm font-semibold">Ističe za 1 dan</span>;
  if (days <= 3)
    return <span className="text-yellow-600 text-sm font-semibold">Ističe za {days} dana</span>;
  if (days <= 7)
    return <span className="text-yellow-500 text-sm font-medium">Ističe za {days} dana</span>;
  return <span className="text-green-600 text-sm">Ističe za {days} dana</span>;
}

function getRowAccent(days) {
  if (days === null) return '';
  if (days <= 1) return 'border-l-4 border-red-400';
  if (days <= 3) return 'border-l-4 border-yellow-400';
  if (days <= 7) return 'border-l-4 border-yellow-300';
  return 'border-l-4 border-green-300';
}

export default function Pantry() {
  const [items, setItems] = useState([]);
  const [ingredients, setIngredients] = useState([]);
  const [loading, setLoading] = useState(true);
  const [showModal, setShowModal] = useState(false);
  const [search, setSearch] = useState('');
  const [formData, setFormData] = useState({ ingredientId: '', quantity: '', unit: '', expiryDate: '' });
  const [formError, setFormError] = useState('');
  const [submitting, setSubmitting] = useState(false);
  const [deletingId, setDeletingId] = useState(null);

  const fetchItems = useCallback(async () => {
    const res = await api.get('/pantry');
    setItems(res.data);
  }, []);

  useEffect(() => {
    const init = async () => {
      try {
        const [pantryRes, ingredientsRes] = await Promise.all([
          api.get('/pantry'),
          api.get('/ingredients'),
        ]);
        setItems(pantryRes.data);
        setIngredients(ingredientsRes.data);
      } catch {
        // items stay empty
      } finally {
        setLoading(false);
      }
    };
    init();
  }, []);

  const handleIngredientChange = (e) => {
    const id = e.target.value;
    const ing = ingredients.find((i) => String(i.id) === id);
    setFormData((prev) => ({
      ...prev,
      ingredientId: id,
      unit: ing?.defaultUnit || ing?.unit || prev.unit,
    }));
  };

  const openModal = () => {
    setFormData({ ingredientId: '', quantity: '', unit: '', expiryDate: '' });
    setFormError('');
    setShowModal(true);
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setFormError('');
    setSubmitting(true);
    try {
      await api.post('/pantry', {
        ingredientId: parseInt(formData.ingredientId),
        quantity: parseFloat(formData.quantity),
        unit: formData.unit || null,
        expirationDate: formData.expiryDate || null,
      });
      setShowModal(false);
      await fetchItems();
    } catch (err) {
      setFormError(err.response?.data?.message || 'Greška pri dodavanju namirnice.');
    } finally {
      setSubmitting(false);
    }
  };

  const handleDelete = async (id) => {
    if (!window.confirm('Obrisati ovu namirnicu iz frižidera?')) return;
    setDeletingId(id);
    try {
      await api.delete(`/pantry/${id}`);
      setItems((prev) => prev.filter((item) => item.id !== id));
    } catch {
      alert('Greška pri brisanju.');
    } finally {
      setDeletingId(null);
    }
  };

  const filtered = items.filter((item) => {
    const name = (item.ingredientName || item.name || '').toLowerCase();
    return name.includes(search.toLowerCase());
  });

  // Group by category; items without a category go into "Ostalo"
  const grouped = filtered.reduce((acc, item) => {
    const cat = item.categoryName || item.category || 'Ostalo';
    if (!acc[cat]) acc[cat] = [];
    acc[cat].push(item);
    return acc;
  }, {});

  const categories = Object.entries(grouped).sort(([a], [b]) => {
    if (a === 'Ostalo') return 1;
    if (b === 'Ostalo') return -1;
    return a.localeCompare(b, 'sr');
  });

  if (loading) {
    return (
      <Layout>
        <div className="flex flex-col items-center justify-center h-64 gap-4">
          <div className="animate-spin w-10 h-10 border-4 border-green-600 border-t-transparent rounded-full" />
          <p className="text-gray-400 text-sm">Učitavanje frižidera...</p>
        </div>
      </Layout>
    );
  }

  return (
    <Layout>
      {/* Header */}
      <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4 mb-8">
        <div>
          <h1 className="text-2xl font-bold text-gray-900">Frižider</h1>
          <p className="text-gray-500 mt-1">
            {items.length} {items.length === 1 ? 'namirnica' : 'namirnica'} u frižideru
          </p>
        </div>
        <button
          onClick={openModal}
          className="flex items-center gap-2 px-5 py-2.5 bg-green-600 hover:bg-green-700 text-white font-medium rounded-xl transition-all shadow-sm hover:shadow-md self-start sm:self-auto"
        >
          <Plus className="w-4 h-4" />
          Dodaj namirnicu
        </button>
      </div>

      {/* Search */}
      {items.length > 0 && (
        <div className="relative mb-6 max-w-sm">
          <Search className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-gray-400" />
          <input
            type="text"
            placeholder="Pretraži namirnice..."
            value={search}
            onChange={(e) => setSearch(e.target.value)}
            className="w-full pl-10 pr-4 py-2.5 rounded-xl border border-gray-200 focus:outline-none focus:ring-2 focus:ring-green-500 text-sm"
          />
        </div>
      )}

      {/* Empty state */}
      {items.length === 0 && (
        <div className="text-center py-20">
          <Package className="w-16 h-16 mx-auto mb-4 text-gray-200" />
          <p className="text-lg font-medium text-gray-400">Frižider je prazan</p>
          <p className="text-sm text-gray-300 mt-1">Kliknite na "Dodaj namirnicu" da počnete</p>
        </div>
      )}

      {/* Items grouped by category */}
      {filtered.length > 0 && (
        <div className="space-y-8">
          {categories.map(([categoryName, categoryItems]) => (
            <div key={categoryName}>
              {/* Category header */}
              <div className="flex items-center gap-3 mb-3">
                <h2 className="text-xs font-bold text-gray-400 uppercase tracking-widest whitespace-nowrap">
                  {categoryName}
                </h2>
                <div className="flex-1 h-px bg-gray-100" />
                <span className="text-xs text-gray-300 font-medium">{categoryItems.length}</span>
              </div>

              {/* Items in this category */}
              <div className="space-y-2">
                {categoryItems.map((item) => {
                  const expiryDate = getItemExpiryDate(item);
                  const days = getDaysUntilExpiry(expiryDate);
                  return (
                    <div
                      key={item.id}
                      className={`bg-white rounded-xl shadow-sm p-4 flex items-center justify-between hover:shadow-md transition-all ${getRowAccent(days)}`}
                    >
                      <div className="flex items-center gap-4 min-w-0">
                        <div className="min-w-0">
                          <p className="font-semibold text-gray-800 truncate">
                            {item.ingredientName || item.name}
                          </p>
                          <p className="text-sm text-gray-400">
                            {item.quantity} {item.unit}
                          </p>
                        </div>
                      </div>

                      <div className="flex items-center gap-6 flex-shrink-0 ml-4">
                        {expiryDate ? (
                          <div className="text-right hidden sm:block">
                            <ExpiryInfo expiryDate={expiryDate} />
                          </div>
                        ) : (
                          <div className="hidden sm:block" />
                        )}
                        <button
                          onClick={() => handleDelete(item.id)}
                          disabled={deletingId === item.id}
                          className="p-2 text-gray-300 hover:text-red-500 hover:bg-red-50 rounded-lg transition-all disabled:opacity-40"
                          title="Obriši"
                        >
                          <Trash2 className="w-4 h-4" />
                        </button>
                      </div>
                    </div>
                  );
                })}
              </div>
            </div>
          ))}
        </div>
      )}

      {search && filtered.length === 0 && items.length > 0 && (
        <div className="text-center py-12">
          <p className="text-gray-400">Nema rezultata za "{search}"</p>
        </div>
      )}

      {/* Add Modal */}
      {showModal && (
        <div className="fixed inset-0 bg-black/50 backdrop-blur-sm flex items-center justify-center z-50 p-4">
          <div className="bg-white rounded-2xl shadow-2xl w-full max-w-md">
            <div className="flex items-center justify-between p-6 border-b border-gray-100">
              <h2 className="text-lg font-semibold text-gray-900">Dodaj namirnicu</h2>
              <button
                onClick={() => setShowModal(false)}
                className="text-gray-400 hover:text-gray-600 transition-colors p-1"
              >
                <X className="w-5 h-5" />
              </button>
            </div>

            <form onSubmit={handleSubmit} className="p-6 space-y-4">
              {formError && (
                <div className="flex items-center gap-2 p-3 bg-red-50 border border-red-200 rounded-xl text-red-700 text-sm">
                  <AlertCircle className="w-4 h-4 flex-shrink-0" />
                  {formError}
                </div>
              )}

              <div>
                <label className="block text-sm font-medium text-gray-700 mb-1">
                  Namirnica <span className="text-red-400">*</span>
                </label>
                <select
                  value={formData.ingredientId}
                  onChange={handleIngredientChange}
                  className="w-full px-4 py-3 rounded-xl border border-gray-200 focus:outline-none focus:ring-2 focus:ring-green-500 text-sm bg-white"
                  required
                >
                  <option value="">Izaberite namirnicu...</option>
                  {ingredients.map((ing) => (
                    <option key={ing.id} value={ing.id}>
                      {ing.name}
                    </option>
                  ))}
                </select>
              </div>

              <div className="grid grid-cols-2 gap-4">
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">
                    Količina <span className="text-red-400">*</span>
                  </label>
                  <input
                    type="number"
                    value={formData.quantity}
                    onChange={(e) => setFormData((p) => ({ ...p, quantity: e.target.value }))}
                    className="w-full px-4 py-3 rounded-xl border border-gray-200 focus:outline-none focus:ring-2 focus:ring-green-500 text-sm"
                    placeholder="npr. 500"
                    min="0"
                    step="any"
                    required
                  />
                </div>
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">Jedinica</label>
                  <input
                    type="text"
                    value={formData.unit}
                    onChange={(e) => setFormData((p) => ({ ...p, unit: e.target.value }))}
                    className="w-full px-4 py-3 rounded-xl border border-gray-200 focus:outline-none focus:ring-2 focus:ring-green-500 text-sm"
                    placeholder="g, ml, kom..."
                  />
                </div>
              </div>

              <div>
                <label className="block text-sm font-medium text-gray-700 mb-1">
                  Datum isteka
                  <span className="text-gray-400 font-normal ml-1">(opcionalno)</span>
                </label>
                <input
                  type="date"
                  value={formData.expiryDate}
                  onChange={(e) => setFormData((p) => ({ ...p, expiryDate: e.target.value }))}
                  className="w-full px-4 py-3 rounded-xl border border-gray-200 focus:outline-none focus:ring-2 focus:ring-green-500 text-sm"
                />
              </div>

              <div className="flex gap-3 pt-2">
                <button
                  type="button"
                  onClick={() => setShowModal(false)}
                  className="flex-1 py-3 border border-gray-200 text-gray-600 font-medium rounded-xl hover:bg-gray-50 transition-colors text-sm"
                >
                  Otkaži
                </button>
                <button
                  type="submit"
                  disabled={submitting}
                  className="flex-1 py-3 bg-green-600 hover:bg-green-700 text-white font-medium rounded-xl transition-all disabled:opacity-50 text-sm"
                >
                  {submitting ? 'Čuvanje...' : 'Dodaj'}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </Layout>
  );
}
