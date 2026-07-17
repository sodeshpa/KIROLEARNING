import { Routes, Route, Navigate } from 'react-router-dom'
import Layout from './components/Layout'
import BarrierCockpit from './pages/BarrierCockpit'
import RiskDashboard from './pages/RiskDashboard'
import ExecutiveCockpit from './pages/ExecutiveCockpit'

export default function App() {
  return (
    <Routes>
      <Route path="/" element={<Layout />}>
        <Route index element={<Navigate to="/barriers" replace />} />
        <Route path="barriers" element={<BarrierCockpit />} />
        <Route path="risk" element={<RiskDashboard />} />
        <Route path="executive" element={<ExecutiveCockpit />} />
      </Route>
    </Routes>
  )
}
