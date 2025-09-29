interface ResultDisplayProps {
  content: string;
}

export default function ResultDisplay({ content }: ResultDisplayProps) {
  if (!content) {
    return null;
  }

  return (
    <div className="w-full max-w-4xl p-6 mt-8 bg-white border border-gray-200 rounded-lg shadow-md">
      <h2 className="mb-4 text-2xl font-bold">Résultat généré</h2>
      <div
        className="prose max-w-none"
        dangerouslySetInnerHTML={{ __html: content }}
      />
    </div>
  );
}