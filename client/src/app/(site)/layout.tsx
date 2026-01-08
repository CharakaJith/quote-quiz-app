import Navbar from '@/components/common/Navbar';

export default function SiteLayout({ children }: { children: React.ReactNode }) {
  return (
    <>
      {/* navbar */}
      <Navbar />

      {/* main content */}
      <main>{children}</main>
    </>
  );
}
