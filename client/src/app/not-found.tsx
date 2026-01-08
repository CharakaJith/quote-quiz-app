import Image from 'next/image';
import Link from 'next/link';

export default function NotFound() {
  return (
    <section className="relative w-full h-screen">
      {/* background image */}
      <Image src="/images/not-found.jpg" alt="Not found background" fill priority className="object-cover" />

      {/* dark overlay */}
      <div className="absolute inset-0 bg-black/60 z-10 backdrop-blur-sm" />

      {/* centered content */}
      <div className="relative z-20 flex flex-col items-center justify-center min-h-screen text-center space-y-4 px-4">
        <h1 className="text-[60px] sm:text-[80px] md:text-[100px] lg:text-[120px] font-extrabold leading-none text-gray-200 drop-shadow-lg">
          404 - Error
        </h1>

        <p className="text-[30px] md:text-[50px] text-gray-200">PAGE NOT FOUND</p>

        <Link href="/">
          <button className="mt-6 flex items-center justify-center w-31 h-13 rounded-lg bg-gray-200 text-black text-lg font-semibold hover:bg-gray-400 cursor-pointer transition-colors duration-400">
            Go back
          </button>
        </Link>
      </div>
    </section>
  );
}
