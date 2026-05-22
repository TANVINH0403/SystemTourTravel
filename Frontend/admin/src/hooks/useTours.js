import { useState, useMemo, useEffect } from 'react';
import { useSearchParams } from 'react-router-dom';
import { tours } from "@/data/mockData";

const ITEMS_PER_PAGE = 6;

export function useTours() {
  const [searchParams] = useSearchParams();
  const [search, setSearch] = useState(searchParams.get('q') || '');
  const [category, setCategory] = useState(searchParams.get('cat') || 'all');
  const [priceRange, setPriceRange] = useState([0, 20000000]);
  const [durationFilter, setDurationFilter] = useState('all');
  const [sortBy, setSortBy] = useState('popular');
  const [page, setPage] = useState(1);
  const [showFilters, setShowFilters] = useState(false);
  const [loading, setLoading] = useState(true);

  // Simulate data loading
  useEffect(() => {
    const timer = setTimeout(() => setLoading(false), 800);
    return () => clearTimeout(timer);
  }, []);

  const filtered = useMemo(() => {
    let result = [...tours];
    if (search) {
      result = result.filter(t => 
        t.name.toLowerCase().includes(search.toLowerCase()) || 
        t.location.toLowerCase().includes(search.toLowerCase())
      );
    }
    if (category !== 'all') {
      result = result.filter(t => t.category === category);
    }
    result = result.filter(t => t.priceAdult >= priceRange[0] && t.priceAdult <= priceRange[1]);
    
    if (durationFilter !== 'all') {
      const d = parseInt(durationFilter);
      result = result.filter(t => d === 5 ? t.duration >= 5 : t.duration === d);
    }
    
    if (sortBy === 'popular') result.sort((a, b) => b.reviewCount - a.reviewCount);
    else if (sortBy === 'price-asc') result.sort((a, b) => a.priceAdult - b.priceAdult);
    else if (sortBy === 'price-desc') result.sort((a, b) => b.priceAdult - a.priceAdult);
    else if (sortBy === 'rating') result.sort((a, b) => b.rating - a.rating);
    
    return result;
  }, [search, category, priceRange, durationFilter, sortBy]);

  const totalPages = Math.ceil(filtered.length / ITEMS_PER_PAGE);
  const paginated = filtered.slice((page - 1) * ITEMS_PER_PAGE, page * ITEMS_PER_PAGE);

  return {
    search,
    setSearch,
    category,
    setCategory,
    priceRange,
    setPriceRange,
    durationFilter,
    setDurationFilter,
    sortBy,
    setSortBy,
    page,
    setPage,
    showFilters,
    setShowFilters,
    loading,
    filtered,
    paginated,
    totalPages
  };
}
