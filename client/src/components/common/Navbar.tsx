import Image from 'next/image';
import Link from 'next/link';

const Navbar: React.FC = () => {
  return (
    <nav className="flex items-center justify-between bg-gray-800 text-gray-900 px-4 py-3 md:px-8 lg:px-10">
      {/* logo */}
      <Link href="/" className="flex items-center gap-2">
        <Image src="/icons/icon.png" alt="Icon" width={50} height={50} className="object-contain" priority />

        <Image src="/images/logo-full.png" alt="Logo" width={240} height={60} className="object-contain" priority />
      </Link>

      {/* buttons */}
      <div className="flex gap-2 text-sm sm:text-base md:text-lg">
        {/* login button */}
        <button className="flex items-center justify-center w-21 h-10 rounded-lg bg-gray-100 text-black text-base font-semibold hover:bg-gray-300 cursor-pointer transition-colors duration-400">
          Login
        </button>
      </div>
    </nav>
  );
};

export default Navbar;
