// src/App.tsx
import UnityCanvas from './components/UnityCanvas';
import MemoryUsageOverlay from './components/MemoryUsageOverlay';
import './App.css';



function App() {
  return (
    <div className="app-shell">
      <UnityCanvas />
      <MemoryUsageOverlay />
    </div>
  );
}

export default App;