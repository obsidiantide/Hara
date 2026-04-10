const Container = ({ children, className = '' }) => {
  return (
    <div className={`max-w-[900px] mx-auto px-6 py-12 ${className}`}>
      {children}
    </div>
  )
}

export default Container
